using System.Net;
using System.Text.RegularExpressions;
using AdCollectorPro.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AdCollectorPro.Infrastructure.Services.MetaAdLibrary;

public sealed record SnapshotEnrichment(
    CreativeType CreativeType,
    string? MediaUrl,
    string? ThumbnailUrl,
    string? LandingPageUrl);

/// <summary>
/// Best-effort enrichment of a single ad from its public ad_snapshot_url
/// page -- a link the official Ad Library API itself returns (project §8:
/// this is not an undocumented/internal endpoint; it's the sanctioned "view
/// this ad" link Meta hands back for every result).
///
/// The ads_archive JSON fields alone don't expose a direct creative media
/// URL or the outbound landing page for regular (non-political) ads, so
/// this does a lightweight parse of the snapshot page's og:* meta tags and
/// its Meta link-shim ("l.facebook.com/l.php?u=...") outbound link.
///
/// This depends entirely on Meta's unversioned page markup and WILL degrade
/// silently as that markup changes -- it never throws and never blocks the
/// collection pipeline; on any failure it just returns null and the
/// corresponding Ad fields stay unset. CTA type/label could not be reliably
/// identified this way (no stable text marker in the static markup) and is
/// deliberately left for a future increment, e.g. Playwright-rendered DOM
/// inspection, rather than guessed. Disable entirely via
/// MetaAdLibraryOptions.EnableSnapshotEnrichment if it becomes unreliable.
/// </summary>
public sealed partial class MetaAdSnapshotEnricher
{
    [GeneratedRegex("""<meta property="og:video(?::secure_url)?" content="(?<url>[^"]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex OgVideoRegex();

    [GeneratedRegex("""<meta property="og:image" content="(?<url>[^"]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex OgImageRegex();

    [GeneratedRegex(@"https://l\.facebook\.com/l\.php\?u=(?<url>[^""&]+)", RegexOptions.IgnoreCase)]
    private static partial Regex OutboundLinkRegex();

    private readonly HttpClient _httpClient;
    private readonly ILogger<MetaAdSnapshotEnricher> _logger;

    public MetaAdSnapshotEnricher(HttpClient httpClient, ILogger<MetaAdSnapshotEnricher> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<SnapshotEnrichment?> TryEnrichAsync(string snapshotUrl, TimeSpan timeout, CancellationToken cancellationToken)
    {
        try
        {
            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            var html = await _httpClient.GetStringAsync(snapshotUrl, linkedCts.Token);

            var videoMatches = OgVideoRegex().Matches(html);
            var imageMatches = OgImageRegex().Matches(html);
            var outboundMatch = OutboundLinkRegex().Match(html);

            var mediaUrl = videoMatches.Count > 0
                ? WebUtility.HtmlDecode(videoMatches[0].Groups["url"].Value)
                : imageMatches.Count > 0
                    ? WebUtility.HtmlDecode(imageMatches[0].Groups["url"].Value)
                    : null;

            var creativeType = videoMatches.Count > 0
                ? CreativeType.Video
                : imageMatches.Count > 1
                    ? CreativeType.Carousel
                    : imageMatches.Count == 1
                        ? CreativeType.Image
                        : CreativeType.Unknown;

            var landingPageUrl = outboundMatch.Success
                ? Uri.UnescapeDataString(outboundMatch.Groups["url"].Value)
                : null;

            return new SnapshotEnrichment(
                CreativeType: creativeType,
                MediaUrl: mediaUrl,
                ThumbnailUrl: imageMatches.Count > 0 ? WebUtility.HtmlDecode(imageMatches[0].Groups["url"].Value) : null,
                LandingPageUrl: landingPageUrl);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            _logger.LogDebug(ex, "Snapshot enrichment failed for {SnapshotUrl}; leaving creative fields unset.", snapshotUrl);
            return null;
        }
    }
}
