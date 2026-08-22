using System.Net.Http.Json;
using System.Text.Json;
using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Application.Common.Models;
using AdCollectorPro.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AdCollectorPro.Infrastructure.Services.Apify;

/// <summary>
/// IAdDataProvider implementation backed by Apify (apify.com) -- a
/// third-party data vendor's own documented, paid REST API -- running
/// curious_coder/facebook-ads-library-scraper. This provider only ever
/// calls Apify's public API contract with your own API token; it does not
/// scrape Meta directly and implements no bot-detection evasion itself
/// (project §8). Whatever the actor does on Apify's infrastructure is
/// between you and Apify's terms of service, same as buying data from any
/// other commercial vendor.
///
/// The input payload (RunActorAndGetItemsAsync) matches this specific
/// actor's confirmed schema (verified against its Apify Console input
/// form: "urls" as an array of {url} objects, plus "count",
/// "scrapeAdDetails", and the dotted "scrapePageAds.*" keys -- those dots
/// are literal flat JSON key characters, not nesting). If you switch to a
/// different actor, this payload will need updating to match its schema.
///
/// <b>Output field caveat:</b> the actor's store page confirms the field
/// set (pageId, pageName, startDate, endDate, isActive, collationCount,
/// adArchiveID, publisherPlatform, and a nested "snapshot" object holding
/// the creative itself) but not the exact casing/nesting inside "snapshot"
/// -- ApifyJsonHelpers tries the confirmed top-level names first, then
/// falls back to plausible snapshot.* variants for ad copy/media. Adjust
/// those candidate lists below if a field comes back empty that a real run
/// shows the actor does provide.
///
/// One Apify actor run returns every matching ad in one response (no
/// separate "resolve page" step like the Graph API), so this provider runs
/// the actor once per ResolveAdvertiserAsync call and caches the results on
/// the instance for the paired GetAdsAsync call. Safe because this class is
/// registered with a scoped (per-request) lifetime.
/// </summary>
public sealed class ApifyAdDataProvider : IAdDataProvider, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ApifyOptions _options;
    private readonly ILogger<ApifyAdDataProvider> _logger;

    private JsonDocument? _cachedDocument;
    private List<JsonElement>? _cachedItems;

    public string ProviderName => "Apify";

    public ApifyAdDataProvider(HttpClient httpClient, IOptions<ApifyOptions> options, ILogger<ApifyAdDataProvider> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<CollectedAdvertiser?> ResolveAdvertiserAsync(string rawInput, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            throw new ArgumentException("rawInput is required.", nameof(rawInput));

        var items = await RunActorAndGetItemsAsync(rawInput, countryCodes, cancellationToken);
        if (items.Count == 0)
            return null;

        // Confirmed live: when a page URL is valid but currently has zero
        // matching ads, this actor returns one special item shaped like
        // { "error": "Ads not found", "pageInfo": { "page_id": "..." } }
        // instead of a normal ad row. "pageInfo.page_id" as a fallback
        // candidate lets that item still resolve to a real advertiser (with
        // zero ads) rather than being misreported as "no advertiser found".
        var topPage = items
            .Select(item => (
                Item: item,
                PageId: ApifyJsonHelpers.GetFirstString(item, "page_id", "pageId", "snapshot.page_id", "page_profile_id", "pageInfo.page_id"),
                PageName: ApifyJsonHelpers.GetFirstString(item, "page_name", "pageName", "snapshot.page_name", "advertiserName")))
            .Where(x => x.PageId is not null)
            .GroupBy(x => (x.PageId, x.PageName))
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        if (topPage is null)
        {
            _logger.LogWarning(
                "Apify actor '{ActorId}' returned {Count} item(s) for '{RawInput}' but none carried a recognizable page id -- " +
                "check the field-name candidates in ApifyJsonHelpers against this actor's actual output.",
                _options.ActorId, items.Count, rawInput);
            return null;
        }

        var (pageId, pageName) = topPage.Key;

        // Confirmed live: full page profile info (URL, Instagram handle)
        // lives under advertiser.page_info.* on this actor, not top-level.
        var representative = topPage.First().Item;
        var pageUrl = ApifyJsonHelpers.GetFirstString(representative, "advertiser.page_info.page_profile_uri", "snapshot.page_profile_uri");
        var instagramHandle = ApifyJsonHelpers.GetFirstString(representative, "advertiser.page_info.ig_username");

        return new CollectedAdvertiser(
            MetaPageId: pageId!,
            PageName: pageName ?? rawInput,
            PageUrl: pageUrl,
            InstagramHandle: instagramHandle,
            Country: countryCodes.Count > 0 ? countryCodes[0] : null);
    }

    public async Task<IReadOnlyList<CollectedAd>> GetAdsAsync(string metaPageId, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(metaPageId))
            throw new ArgumentException("metaPageId is required.", nameof(metaPageId));

        if (_cachedItems is null)
        {
            // The Application-layer orchestrator always calls
            // ResolveAdvertiserAsync first within the same request -- this
            // only fires if something calls this provider out of order.
            throw new InvalidOperationException(
                "ApifyAdDataProvider.GetAdsAsync was called before ResolveAdvertiserAsync populated this instance's result cache.");
        }

        var itemsForPage = _cachedItems.Where(item => string.Equals(
            ApifyJsonHelpers.GetFirstString(item, "page_id", "pageId", "snapshot.page_id", "page_profile_id"),
            metaPageId,
            StringComparison.Ordinal));

        return MapAndGroupAds(itemsForPage);
    }

    // --- Apify actor invocation ------------------------------------------

    private async Task<IReadOnlyList<JsonElement>> RunActorAndGetItemsAsync(string query, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken)
    {
        if (_cachedItems is not null)
            return _cachedItems;

        var primaryCountry = countryCodes.Count > 0 ? countryCodes[0] : "ALL";
        var searchUrl = ApifySearchUrlBuilder.Build(query, primaryCountry);

        // Matches curious_coder/facebook-ads-library-scraper's actual input
        // schema exactly (confirmed via its Apify Console input form) --
        // "urls" must be an array of {url} objects, not bare strings, and
        // the "scrapePageAds.*" keys are literal dotted key names.
        var input = new Dictionary<string, object?>
        {
            ["urls"] = new[] { new { url = searchUrl } },
            ["count"] = _options.MaxAdsPerCollection,
            ["scrapeAdDetails"] = _options.ScrapeAdDetails,
            ["scrapePageAds.activeStatus"] = _options.ActiveStatus,
            ["scrapePageAds.countryCode"] = primaryCountry,
            ["scrapePageAds.sortBy"] = _options.SortBy,
        };

        var requestUrl = $"acts/{Uri.EscapeDataString(_options.ActorId)}/run-sync-get-dataset-items?timeout={_options.RunTimeoutSeconds}&format=json";

        using var response = await _httpClient.PostAsJsonAsync(requestUrl, input, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        _cachedDocument = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        if (_cachedDocument.RootElement.ValueKind != JsonValueKind.Array)
        {
            _logger.LogWarning("Apify actor '{ActorId}' returned a non-array response; treating this search as zero results.", _options.ActorId);
            _cachedItems = [];
            return _cachedItems;
        }

        _cachedItems = _cachedDocument.RootElement.EnumerateArray().Take(_options.MaxAdsPerCollection).ToList();
        return _cachedItems;
    }

    // --- Mapping -----------------------------------------------------------

    private IReadOnlyList<CollectedAd> MapAndGroupAds(IEnumerable<JsonElement> items)
    {
        var mapped = new List<(CollectedAd Ad, bool HasExplicitVariationCount)>();
        var skipped = 0;

        foreach (var item in items)
        {
            var result = MapAd(item);
            if (result is null)
            {
                skipped++;
                continue;
            }

            mapped.Add(result.Value);
        }

        if (skipped > 0)
        {
            _logger.LogWarning(
                "Skipped {Count} Apify dataset item(s) with no recognizable ad archive id -- " +
                "check the field-name candidates in ApifyJsonHelpers against this actor's actual output.",
                skipped);
        }

        // Same observable (not invented) scale-proxy fallback as
        // MetaAdLibraryProvider: currently-Active ads sharing identical
        // primary text count as variations of each other -- but only for
        // ads where the actor didn't already report an explicit collation/
        // variation count (project §5).
        var activeTextGroupCounts = mapped
            .Where(x => !x.HasExplicitVariationCount && x.Ad.Status == AdStatus.Active && !string.IsNullOrWhiteSpace(x.Ad.PrimaryText))
            .GroupBy(x => x.Ad.PrimaryText!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        return mapped
            .Select(x => x.HasExplicitVariationCount
                ? x.Ad
                : x.Ad with
                {
                    ActiveVariationCount = x.Ad.Status == AdStatus.Active
                        && !string.IsNullOrWhiteSpace(x.Ad.PrimaryText)
                        && activeTextGroupCounts.TryGetValue(x.Ad.PrimaryText!.Trim(), out var count)
                            ? count
                            : 1
                })
            .ToList();
    }

    private (CollectedAd Ad, bool HasExplicitVariationCount)? MapAd(JsonElement item)
    {
        // "adArchiveID" is this actor's confirmed field name (Apify store
        // page field list: "Ad Archive ID"); the rest are defensive fallbacks.
        // Field names below are ordered with the confirmed real ones first
        // (verified live against curious_coder/facebook-ads-library-scraper
        // output -- see class remarks), then defensive fallbacks in case a
        // future actor version renames something.
        var archiveId = ApifyJsonHelpers.GetFirstString(item, "ad_archive_id", "adArchiveID", "adArchiveId", "archiveId", "id", "adId");
        if (archiveId is null)
            return null; // dropped, never given a fabricated id -- would break re-collection dedupe (project §11)

        var snapshotUrl = ApifyJsonHelpers.GetFirstString(item, "ad_library_url", "url", "adSnapshotUrl", "ad_snapshot_url", "snapshotUrl")
            ?? $"https://www.facebook.com/ads/library/?id={archiveId}";

        // The creative itself lives entirely under the nested "snapshot" object.
        var primaryText = ApifyJsonHelpers.GetFirstString(item, "snapshot.body.text", "snapshot.body", "snapshot.caption", "body", "text");
        var headline = ApifyJsonHelpers.GetFirstString(item, "snapshot.title", "title", "headline", "snapshot.link_title");
        var description = ApifyJsonHelpers.GetFirstString(item, "snapshot.link_description", "linkDescription", "description");
        var callToAction = ApifyJsonHelpers.GetFirstString(item, "snapshot.cta_text", "cta_text", "ctaText", "callToAction");
        var landingPageUrl = ApifyJsonHelpers.GetFirstString(item, "snapshot.link_url", "link_url", "linkUrl", "ctaUrl", "cta_url");

        var videoUrl =
            ApifyJsonHelpers.GetFirstFromObjectArray(item, "snapshot.videos", "video_hd_url", "video_sd_url", "videoHdUrl", "videoSdUrl")
            ?? ApifyJsonHelpers.GetFirstFromObjectArray(item, "videos", "video_hd_url", "video_sd_url")
            ?? ApifyJsonHelpers.GetFirstString(item, "videoUrl");

        var imageUrl =
            ApifyJsonHelpers.GetFirstFromObjectArray(item, "snapshot.images", "original_image_url", "resized_image_url", "originalImageUrl")
            ?? ApifyJsonHelpers.GetFirstFromObjectArray(item, "images", "original_image_url", "resized_image_url")
            ?? ApifyJsonHelpers.GetFirstString(item, "imageUrl");

        var mediaUrl = videoUrl ?? imageUrl;
        var creativeType = videoUrl is not null ? CreativeType.Video : imageUrl is not null ? CreativeType.Image : CreativeType.Unknown;

        // Confirmed live: start_date/end_date come back as Unix-seconds JSON
        // *numbers*, not strings -- GetFirstDate handles both.
        var startDate = ApifyJsonHelpers.GetFirstDate(item, "start_date", "startDate", "start_date_formatted", "adDeliveryStartTime")
            ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var endDate = ApifyJsonHelpers.GetFirstDate(item, "end_date", "endDate", "end_date_formatted", "adDeliveryStopTime");

        var isActive = ApifyJsonHelpers.GetFirstBool(item, "is_active", "isActive", "active") ?? !endDate.HasValue;
        var status = isActive ? AdStatus.Active : AdStatus.Inactive;

        var platforms = MapPlatforms(ApifyJsonHelpers.GetFirstStringArray(item, "publisher_platform", "publisherPlatform", "platforms"));

        // "targeted_or_reached_countries" exists on this actor but comes
        // back as an array (usually empty) rather than a single string --
        // not useful for a per-ad country string, so not attempted here.
        var country = ApifyJsonHelpers.GetFirstString(item, "country", "reachedCountry");

        var explicitVariationCount = ApifyJsonHelpers.GetFirstInt(item, "collationCount", "collation_count", "variationCount");

        var ad = new CollectedAd(
            MetaAdArchiveId: archiveId,
            AdLibraryUrl: snapshotUrl,
            CreativeType: creativeType,
            StartDate: startDate,
            Status: status,
            Platforms: platforms,
            PrimaryText: primaryText,
            Headline: headline,
            Description: description,
            CallToAction: callToAction,
            MediaUrl: mediaUrl,
            ThumbnailUrl: imageUrl,
            LandingPageUrl: landingPageUrl,
            EndDate: endDate,
            Country: country,
            ActiveVariationCount: explicitVariationCount is > 0 ? explicitVariationCount.Value : 1);

        return (ad, explicitVariationCount is > 0);
    }

    private static AdPlatform MapPlatforms(IReadOnlyList<string> platformStrings)
    {
        var result = AdPlatform.None;
        foreach (var platform in platformStrings)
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

    // --- Error handling ------------------------------------------------------

    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        string? message = null;
        try
        {
            var envelope = await response.Content.ReadFromJsonAsync<ApifyErrorEnvelope>(cancellationToken: cancellationToken);
            message = envelope?.Error?.Message;
        }
        catch (JsonException)
        {
            // Non-JSON error body -- fall through to the generic message below.
        }

        _logger.LogWarning("Apify actor run failed with {StatusCode}: {Message}", response.StatusCode, message);

        throw new HttpRequestException(
            message is null
                ? $"Apify actor run failed with status {(int)response.StatusCode}."
                : $"Apify actor run failed ({response.StatusCode}): {message}");
    }

    public void Dispose() => _cachedDocument?.Dispose();

    private sealed record ApifyErrorEnvelope(ApifyError? Error);

    private sealed record ApifyError(string? Type, string? Message);
}
