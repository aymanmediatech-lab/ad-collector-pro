using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Application.Searches;

/// <summary>Status/summary view of a search job (GET /api/searches/{id}).</summary>
public sealed record SearchJobDto(
    Guid Id,
    string RawInput,
    SearchInputType InputType,
    string CountryCodes,
    SearchJobStatus Status,
    string? ErrorMessage,
    int TotalAdsFound,
    AdvertiserSummaryDto? Advertiser,
    DateTime CreatedAt,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    /// <summary>
    /// True when this response was served from the search cache (project
    /// addendum: Smart Caching &amp; Quota Protection) instead of running the
    /// third-party provider -- always false for plain GET lookups, only set
    /// true by POST /api/searches when it reused a prior completed job.
    /// </summary>
    bool IsCached = false,
    /// <summary>When the underlying data was actually last collected from the provider -- CompletedAt for a completed job, null otherwise.</summary>
    DateTime? LastUpdatedUtc = null);

public sealed record AdvertiserSummaryDto(
    Guid Id,
    string MetaPageId,
    string PageName,
    string? PageUrl,
    string? InstagramHandle,
    string? Country);
