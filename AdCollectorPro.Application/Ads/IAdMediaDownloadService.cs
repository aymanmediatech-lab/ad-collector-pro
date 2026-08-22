namespace AdCollectorPro.Application.Ads;

/// <summary>Fetched media ready to hand back to the browser as a file download (project item 2).</summary>
public sealed record MediaDownloadResult(byte[] Content, string ContentType, string FileName);

/// <summary>
/// Fetches an ad's own creative media (video/image) server-side and hands
/// it back as bytes, so the browser can download it with one click even
/// though the source CDN URL is cross-origin and usually doesn't allow
/// direct `download`-attribute saves from arbitrary origins.
/// </summary>
public interface IAdMediaDownloadService
{
    /// <summary>Null when the ad doesn't exist, has no media URL, or the fetch failed.</summary>
    Task<MediaDownloadResult?> DownloadAsync(Guid adId, CancellationToken cancellationToken = default);
}
