using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Single source of truth for turning an Ad + its freshly-computed
/// WinningScoreResult into a WinningAdDto. Shared by SearchQueryService
/// (search results) and the saved-creatives feature (project §17 — no
/// duplicate mapping logic) so both surfaces show identical numbers.
/// </summary>
public static class WinningAdMapper
{
    public static WinningAdDto ToDto(Ad ad, WinningScoreResult score, bool isSaved) => new(
        ad.Id,
        ad.MetaAdArchiveId,
        ad.AdLibraryUrl,
        ad.CreativeType,
        ad.PrimaryText,
        ad.Headline,
        ad.Description,
        ad.CallToAction,
        ad.MediaUrl,
        ad.ThumbnailUrl,
        ad.LandingPageUrl,
        ad.Country,
        ad.Platforms,
        ad.StartDate,
        ad.EndDate,
        ad.IsActive,
        ad.RunningDays,
        ad.ActiveVariationCount,
        score.TotalScore,
        score.DurationScore,
        score.ScaleProxyScore,
        score.Signals,
        isSaved);
}
