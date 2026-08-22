namespace AdCollectorPro.Application.Searches;

/// <summary>Read-side queries over completed/in-progress search jobs.</summary>
public interface ISearchQueryService
{
    /// <summary>Null when no search job with this Id exists.</summary>
    Task<SearchJobDto?> GetByIdAsync(Guid searchJobId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ads for this job matching <paramref name="query"/>'s filters, sorted
    /// per its SortBy. Null when the search job itself doesn't exist; an
    /// empty list means the job exists but nothing matched the filters.
    /// </summary>
    Task<IReadOnlyList<WinningAdDto>?> GetWinningAdsAsync(Guid searchJobId, WinningAdsQuery query, CancellationToken cancellationToken = default);
}
