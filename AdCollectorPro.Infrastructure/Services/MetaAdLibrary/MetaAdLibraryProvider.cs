using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Application.Common.Models;
using AdCollectorPro.Domain.Enums;
using AdCollectorPro.Infrastructure.Services.MetaAdLibrary.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AdCollectorPro.Infrastructure.Services.MetaAdLibrary;

/// <summary>
/// IAdDataProvider implementation backed by Meta's official, documented Ad
/// Library Graph API (https://www.facebook.com/ads/library/api) -- not
/// Meta's internal/undocumented site endpoints. Per project §8, official
/// public interfaces are preferred over reverse-engineered ones; this
/// provider never attempts to bypass authentication, rate limits, or
/// access controls, and every request carries the caller's own access
/// token.
///
/// The JSON API alone does not expose direct creative media URLs or the
/// outbound landing page for regular (non-political) ads. For those fields
/// this provider does a best-effort, non-throwing parse of each ad's public
/// ad_snapshot_url page (a link the API itself returns) -- see
/// MetaAdSnapshotEnricher. Those specific fields (MediaUrl, ThumbnailUrl,
/// LandingPageUrl, CreativeType) may legitimately come back null and should
/// be treated as best-effort, not guaranteed. CallToAction could not be
/// reliably extracted this way and is intentionally left null rather than
/// guessed (project §5 -- observable data only).
/// </summary>
public sealed class MetaAdLibraryProvider : IAdDataProvider
{
    private const string AdsArchiveFields =
        "id,page_id,page_name,ad_creative_bodies,ad_creative_link_captions,ad_creative_link_descriptions," +
        "ad_creative_link_titles,ad_delivery_start_time,ad_delivery_stop_time,ad_snapshot_url,publisher_platforms";

    private readonly HttpClient _httpClient;
    private readonly MetaAdLibraryOptions _options;
    private readonly MetaAdSnapshotEnricher _snapshotEnricher;
    private readonly ILogger<MetaAdLibraryProvider> _logger;

    public string ProviderName => "MetaAdLibrary";

    public MetaAdLibraryProvider(
        HttpClient httpClient,
        IOptions<MetaAdLibraryOptions> options,
        MetaAdSnapshotEnricher snapshotEnricher,
        ILogger<MetaAdLibraryProvider> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _snapshotEnricher = snapshotEnricher;
        _logger = logger;
    }

    public async Task<CollectedAdvertiser?> ResolveAdvertiserAsync(string rawInput, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            throw new ArgumentException("rawInput is required.", nameof(rawInput));

        var identifier = MetaPageInputResolver.Resolve(rawInput);

        if (identifier.Kind is MetaInputKind.PageId or MetaInputKind.Username)
        {
            var page = await TryGetPageNodeAsync(identifier.Value, cancellationToken);
            if (page is not null)
                return new CollectedAdvertiser(page.Id, page.Name ?? identifier.Value, page.Link, InstagramHandle: null, Country: null);
        }

        // Direct node lookup failed (or input was never a direct
        // identifier to begin with) -- fall back to an Ad Library text
        // search and resolve to whichever page appears most often in the
        // results (project §3 item 1: resolver must accept name/handle/URL/ID).
        return await ResolveViaAdSearchAsync(identifier.Value, countryCodes, cancellationToken);
    }

    public async Task<IReadOnlyList<CollectedAd>> GetAdsAsync(string metaPageId, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(metaPageId))
            throw new ArgumentException("metaPageId is required.", nameof(metaPageId));

        var nodes = await FetchAllAdsAsync(metaPageId, countryCodes, cancellationToken);

        var ads = new List<CollectedAd>(nodes.Count);
        foreach (var node in nodes)
        {
            ads.Add(await MapAdAsync(node, cancellationToken));
        }

        return ApplyActiveVariationGrouping(ads);
    }

    // --- Advertiser resolution -------------------------------------------

    private async Task<GraphApiPageDto?> TryGetPageNodeAsync(string idOrUsername, CancellationToken cancellationToken)
    {
        var url = $"{_options.GraphApiVersion}/{Uri.EscapeDataString(idOrUsername)}?fields=id,name,link";

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogInformation(
                "Meta Graph API page lookup for '{IdOrUsername}' returned {StatusCode}; falling back to Ad Library search.",
                idOrUsername, response.StatusCode);
            return null;
        }

        return await response.Content.ReadFromJsonAsync<GraphApiPageDto>(cancellationToken: cancellationToken);
    }

    private async Task<CollectedAdvertiser?> ResolveViaAdSearchAsync(string searchTerm, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken)
    {
        var url = BuildAdsArchiveUrl(searchPageIds: null, searchTerms: searchTerm, after: null, limit: 25, fields: "page_id,page_name", countryCodes: countryCodes);

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        var payload = await response.Content.ReadFromJsonAsync<AdArchiveResponseDto>(cancellationToken: cancellationToken);
        if (payload is null || payload.Data.Count == 0)
            return null;

        var topPage = payload.Data
            .Where(a => a.PageId is not null)
            .GroupBy(a => (a.PageId, a.PageName))
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        if (topPage is null)
            return null;

        var (pageId, pageName) = topPage.Key;

        // Best-effort canonical URL for the resolved page; not fatal if it fails.
        var page = await TryGetPageNodeAsync(pageId!, cancellationToken);

        return new CollectedAdvertiser(pageId!, pageName ?? page?.Name ?? searchTerm, page?.Link, InstagramHandle: null, Country: null);
    }

    // --- Ad collection -----------------------------------------------------

    private async Task<IReadOnlyList<AdArchiveNodeDto>> FetchAllAdsAsync(string pageId, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken)
    {
        var results = new List<AdArchiveNodeDto>();
        string? after = null;

        do
        {
            var url = BuildAdsArchiveUrl(searchPageIds: [pageId], searchTerms: null, after: after, limit: _options.PageSize, fields: AdsArchiveFields, countryCodes: countryCodes);

            using var response = await _httpClient.GetAsync(url, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var payload = await response.Content.ReadFromJsonAsync<AdArchiveResponseDto>(cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException("Meta Ad Library API returned an empty response.");

            results.AddRange(payload.Data);
            after = payload.Paging?.Cursors?.After;
        }
        while (after is not null && results.Count < _options.MaxAdsPerCollection);

        return results;
    }

    private async Task<CollectedAd> MapAdAsync(AdArchiveNodeDto node, CancellationToken cancellationToken)
    {
        var startDate = node.AdDeliveryStartTime.HasValue
            ? DateOnly.FromDateTime(node.AdDeliveryStartTime.Value.UtcDateTime)
            : DateOnly.FromDateTime(DateTime.UtcNow);

        var endDate = node.AdDeliveryStopTime.HasValue
            ? DateOnly.FromDateTime(node.AdDeliveryStopTime.Value.UtcDateTime)
            : (DateOnly?)null;

        // The API doesn't return an explicit "is active" flag for a single
        // ad on this endpoint; absence of a stop time is the observable
        // signal that the ad is still running.
        var status = endDate.HasValue ? AdStatus.Inactive : AdStatus.Active;

        SnapshotEnrichment? enrichment = null;
        if (_options.EnableSnapshotEnrichment && !string.IsNullOrWhiteSpace(node.AdSnapshotUrl))
        {
            enrichment = await _snapshotEnricher.TryEnrichAsync(
                node.AdSnapshotUrl!,
                TimeSpan.FromSeconds(_options.SnapshotEnrichmentTimeoutSeconds),
                cancellationToken);
        }

        return new CollectedAd(
            MetaAdArchiveId: node.Id,
            AdLibraryUrl: node.AdSnapshotUrl ?? $"https://www.facebook.com/ads/library/?id={node.Id}",
            CreativeType: enrichment?.CreativeType ?? CreativeType.Unknown,
            StartDate: startDate,
            Status: status,
            Platforms: MapPlatforms(node.PublisherPlatforms),
            PrimaryText: FirstNonEmpty(node.AdCreativeBodies),
            Headline: FirstNonEmpty(node.AdCreativeLinkTitles),
            Description: FirstNonEmpty(node.AdCreativeLinkDescriptions),
            CallToAction: null, // not reliably available -- see class remarks
            MediaUrl: enrichment?.MediaUrl,
            ThumbnailUrl: enrichment?.ThumbnailUrl,
            LandingPageUrl: enrichment?.LandingPageUrl,
            EndDate: endDate,
            Country: null,
            ActiveVariationCount: 1); // grouped below once every ad for the page is known
    }

    /// <summary>
    /// The Ad Library API doesn't group ads into "creative variations" for
    /// you. As an observable (not invented) proxy, currently-Active ads
    /// that share exactly the same primary text are counted as variations
    /// of each other -- project §5 prefers a directly observable fact over
    /// a guessed similarity grouping.
    /// </summary>
    private static IReadOnlyList<CollectedAd> ApplyActiveVariationGrouping(List<CollectedAd> ads)
    {
        var activeTextGroupCounts = ads
            .Where(a => a.Status == AdStatus.Active && !string.IsNullOrWhiteSpace(a.PrimaryText))
            .GroupBy(a => a.PrimaryText!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        return ads
            .Select(a => a with
            {
                ActiveVariationCount = a.Status == AdStatus.Active
                    && !string.IsNullOrWhiteSpace(a.PrimaryText)
                    && activeTextGroupCounts.TryGetValue(a.PrimaryText!.Trim(), out var count)
                        ? count
                        : 1
            })
            .ToList();
    }

    private static AdPlatform MapPlatforms(IReadOnlyList<string>? publisherPlatforms)
    {
        if (publisherPlatforms is null || publisherPlatforms.Count == 0)
            return AdPlatform.None;

        var result = AdPlatform.None;
        foreach (var platform in publisherPlatforms)
        {
            result |= platform.ToUpperInvariant() switch
            {
                "FACEBOOK" => AdPlatform.Facebook,
                "INSTAGRAM" => AdPlatform.Instagram,
                "MESSENGER" => AdPlatform.Messenger,
                "AUDIENCE_NETWORK" => AdPlatform.AudienceNetwork,
                "THREADS" => AdPlatform.Threads,
                _ => AdPlatform.None // unrecognized/new platform strings are ignored, never guessed
            };
        }

        return result;
    }

    private static string? FirstNonEmpty(IReadOnlyList<string>? values) =>
        values?.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));

    // --- Request building / error handling ----------------------------------

    private string BuildAdsArchiveUrl(IReadOnlyList<string>? searchPageIds, string? searchTerms, string? after, int limit, string fields, IReadOnlyList<string>? countryCodes = null)
    {
        // Prefer the caller's request-scoped countries (project §3 "Filter
        // ads based on... Country"); fall back to the configured default
        // when the caller didn't specify any (e.g. "GLOBAL" resolves to an
        // empty list upstream).
        var effectiveCountries = countryCodes is { Count: > 0 } ? countryCodes : _options.AdReachedCountries;
        var countries = string.Join(",", effectiveCountries.Select(c => $"\"{c}\""));

        var url = new StringBuilder()
            .Append($"{_options.GraphApiVersion}/ads_archive")
            .Append($"?ad_reached_countries=[{countries}]")
            .Append("&ad_active_status=ALL")
            .Append($"&fields={Uri.EscapeDataString(fields)}")
            .Append($"&limit={limit}");

        if (searchPageIds is { Count: > 0 })
        {
            var ids = string.Join(",", searchPageIds.Select(id => $"\"{id}\""));
            url.Append($"&search_page_ids=[{ids}]");
        }

        if (!string.IsNullOrWhiteSpace(searchTerms))
            url.Append($"&search_terms={Uri.EscapeDataString(searchTerms)}");

        if (!string.IsNullOrWhiteSpace(after))
            url.Append($"&after={Uri.EscapeDataString(after)}");

        return url.ToString();
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        string? message = null;
        try
        {
            var envelope = await response.Content.ReadFromJsonAsync<GraphApiErrorEnvelope>(cancellationToken: cancellationToken);
            message = envelope?.Error?.Message;
        }
        catch (JsonException)
        {
            // Non-JSON error body (e.g. an HTML error page) -- fall through to the generic message below.
        }

        _logger.LogWarning("Meta Ad Library API request failed with {StatusCode}: {Message}", response.StatusCode, message);

        throw new HttpRequestException(
            message is null
                ? $"Meta Ad Library API request failed with status {(int)response.StatusCode}."
                : $"Meta Ad Library API error ({response.StatusCode}): {message}");
    }
}
