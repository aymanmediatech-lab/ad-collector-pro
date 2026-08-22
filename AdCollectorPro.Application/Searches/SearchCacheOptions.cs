namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Configurable knobs for the search-result cache (smart caching / quota
/// protection), bound from appsettings.json (section "SearchCache") via
/// IOptions&lt;SearchCacheOptions&gt;. A completed SearchJob for the same
/// normalized query + country scope is reused as-is -- 0 provider calls,
/// 0 scraper credits -- until it's older than <see cref="TtlHours"/> or the
/// caller explicitly asks for a ForceRefresh.
/// </summary>
public class SearchCacheOptions
{
    public const string SectionName = "SearchCache";

    /// <summary>How many hours a completed search stays eligible to serve future identical searches instantly.</summary>
    public int TtlHours { get; set; } = 48;

    public void Validate()
    {
        if (TtlHours <= 0)
            throw new InvalidOperationException($"{nameof(TtlHours)} must be positive.");
    }
}
