using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction for the <see cref="SearchJob"/> aggregate root.
/// </summary>
public interface ISearchJobRepository
{
    Task AddAsync(SearchJob searchJob, CancellationToken cancellationToken = default);

    /// <summary>
    /// Read-only lookup for status/summary display (GET /api/searches/{id}).
    /// Includes the resolved Advertiser, not the (potentially large) Ads
    /// collection.
    /// </summary>
    Task<SearchJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Read-only lookup including collected Ads (GET
    /// /api/searches/{id}/winning-ads). Kept separate from
    /// <see cref="GetByIdAsync"/> so the cheap status-check path never pays
    /// for loading ad rows it doesn't need.
    /// </summary>
    Task<SearchJob?> GetByIdWithAdsAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Smart caching / quota protection: the most recently completed job for
    /// <paramref name="normalizedRawInput"/> (trimmed, lowercased) and
    /// exactly <paramref name="countryCodes"/> (same joined format as
    /// <see cref="SearchJob.CountryCodes"/>), completed at or after
    /// <paramref name="sinceUtc"/>. Null when no such job exists, so the
    /// caller falls through to a real provider call.
    /// </summary>
    Task<SearchJob?> FindRecentCompletedAsync(
        string normalizedRawInput,
        string countryCodes,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default);
}
