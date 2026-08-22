namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Runs the full search pipeline: resolve advertiser -> collect ads -> score
/// -> persist (project §3 items 1-6). MVP executes this inline/synchronously
/// per §14 ("choose the simplest solution appropriate for current scale") so
/// the pipeline is immediately testable end-to-end in Swagger. Swap the
/// implementation for a queued BackgroundService without changing any caller
/// once collection volume/latency requires it — the interface doesn't change.
/// </summary>
public interface ISearchOrchestrator
{
    /// <summary>
    /// Executes the pipeline for <paramref name="rawInput"/> and returns the
    /// resulting SearchJob's Id. Always persists a job — including a Failed
    /// one with ErrorMessage set — rather than throwing, so callers can
    /// always look up what happened via ISearchQueryService.
    /// <para>
    /// Smart caching (project addendum): unless <paramref name="forceRefresh"/>
    /// is true, a completed job for the same normalized query + country
    /// scope within the configured TTL (see <see cref="SearchCacheOptions"/>)
    /// is reused as-is instead of calling the third-party provider again —
    /// 0 API calls, 0 scraper credits. <see cref="SearchExecutionResult.IsCached"/>
    /// tells the caller which happened.
    /// </para>
    /// </summary>
    Task<SearchExecutionResult> ExecuteAsync(
        string rawInput,
        string? countryScope = null,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default);
}

/// <summary>Outcome of <see cref="ISearchOrchestrator.ExecuteAsync"/> -- which SearchJob to look up, and whether it was served from cache.</summary>
public sealed record SearchExecutionResult(Guid SearchJobId, bool IsCached);
