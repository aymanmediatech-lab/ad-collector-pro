using AdCollectorPro.Application.Ads;
using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AdCollectorPro.Infrastructure.Services;

/// <inheritdoc cref="IAdMediaDownloadService" />
public sealed class MediaDownloadService : IAdMediaDownloadService
{
    /// <summary>Safety cap so one download request can't buffer an unbounded response into memory.</summary>
    private const long MaxContentLengthBytes = 50 * 1024 * 1024; // 50 MB

    private readonly HttpClient _httpClient;
    private readonly IAdRepository _adRepository;
    private readonly ILogger<MediaDownloadService> _logger;

    public MediaDownloadService(HttpClient httpClient, IAdRepository adRepository, ILogger<MediaDownloadService> logger)
    {
        _httpClient = httpClient;
        _adRepository = adRepository;
        _logger = logger;
    }

    public async Task<MediaDownloadResult?> DownloadAsync(Guid adId, CancellationToken cancellationToken = default)
    {
        var ad = await _adRepository.GetByIdAsync(adId, cancellationToken);
        if (ad is null)
            return null;

        var sourceUrl = ad.MediaUrl ?? ad.ThumbnailUrl;
        if (string.IsNullOrWhiteSpace(sourceUrl))
        {
            _logger.LogInformation("Ad {AdId} has no MediaUrl/ThumbnailUrl to download.", adId);
            return null;
        }

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(sourceUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            // DNS failure, connection refused, TLS error, per-request timeout,
            // etc. -- a broken/expired CDN link should surface as a clean
            // 404 to the caller, not an unhandled 500 (project §7/§15).
            _logger.LogWarning(ex, "Media download for ad {AdId} failed while fetching {Url}.", adId, sourceUrl);
            return null;
        }

        using var _ = response;

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Media download for ad {AdId} failed with {StatusCode} fetching {Url}.", adId, response.StatusCode, sourceUrl);
            return null;
        }

        if (response.Content.Headers.ContentLength is > MaxContentLengthBytes)
        {
            _logger.LogWarning(
                "Media for ad {AdId} reports {Length} bytes, over the {MaxMb} MB download cap -- refusing.",
                adId, response.Content.Headers.ContentLength, MaxContentLengthBytes / 1024 / 1024);
            return null;
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        if (bytes.LongLength > MaxContentLengthBytes)
        {
            // Content-Length wasn't present/trustworthy -- enforce after the fact too.
            _logger.LogWarning("Media for ad {AdId} was {Length} bytes after download, over the cap -- discarding.", adId, bytes.LongLength);
            return null;
        }

        var contentType = response.Content.Headers.ContentType?.MediaType
            ?? (ad.CreativeType == CreativeType.Video ? "video/mp4" : "image/jpeg");

        var fileName = $"{SanitizeForFileName(ad.MetaAdArchiveId)}{GuessExtension(contentType, sourceUrl)}";

        return new MediaDownloadResult(bytes, contentType, fileName);
    }

    private static string GuessExtension(string contentType, string sourceUrl)
    {
        var fromContentType = contentType.ToLowerInvariant() switch
        {
            "video/mp4" => ".mp4",
            "video/quicktime" => ".mov",
            "video/webm" => ".webm",
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "image/gif" => ".gif",
            _ => null,
        };

        if (fromContentType is not null)
            return fromContentType;

        // Fall back to whatever extension the source URL itself carries.
        var pathExtension = Path.GetExtension(new Uri(sourceUrl).AbsolutePath);
        return string.IsNullOrWhiteSpace(pathExtension) ? ".bin" : pathExtension;
    }

    private static string SanitizeForFileName(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = value.Select(c => invalid.Contains(c) ? '_' : c).ToArray();
        return new string(chars);
    }
}
