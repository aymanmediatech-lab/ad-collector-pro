namespace AdCollectorPro.Application.Searches;

/// <summary>Media-type facet for the "Videos Only / Images Only" tabs (project item 1).</summary>
public enum MediaTypeFilter
{
    All,
    Video,
    Image,
}

/// <summary>Sort options for the results grid (project item 1).</summary>
public enum WinningAdsSortBy
{
    WinningScore,
    RunningDays,
    ActiveVariationCount,
    StartDate,
}

/// <summary>
/// Filter/sort parameters for GET /api/searches/{id}/winning-ads (and the
/// export endpoint, which shares the same shape so "export" always means
/// "export exactly what I'm looking at"). MinRunningDays replaces the old
/// hardcoded 60-day cutoff -- 0 means "show every collected ad", letting
/// users browse ads that haven't reached winning-candidate status yet
/// (project item 1: "Allow the user to see all collected ads").
/// </summary>
public sealed record WinningAdsQuery(
    int Top = 10,
    int MinRunningDays = 60,
    MediaTypeFilter MediaType = MediaTypeFilter.All,
    WinningAdsSortBy SortBy = WinningAdsSortBy.WinningScore);
