using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Domain.Entities;
using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Application.Searches;

/// <summary>
/// Pure filter/sort/score logic for the results grid, pulled out of
/// SearchQueryService so it's testable without a database (project §16).
/// </summary>
public static class WinningAdsRanker
{
    public static IReadOnlyList<(Ad Ad, WinningScoreResult Score)> Rank(
        IEnumerable<Ad> ads,
        IWinningScoreCalculator winningScoreCalculator,
        WinningAdsQuery query)
    {
        var scored = ads
            .Select(ad => (Ad: ad, Score: winningScoreCalculator.Calculate(new AdScoringInput(ad.RunningDays, ad.ActiveVariationCount))))
            .Where(x => x.Ad.RunningDays >= query.MinRunningDays)
            .Where(x => query.MediaType switch
            {
                MediaTypeFilter.Video => x.Ad.CreativeType == CreativeType.Video,
                MediaTypeFilter.Image => x.Ad.CreativeType == CreativeType.Image,
                _ => true,
            });

        var ordered = query.SortBy switch
        {
            WinningAdsSortBy.RunningDays => scored.OrderByDescending(x => x.Ad.RunningDays),
            WinningAdsSortBy.ActiveVariationCount => scored.OrderByDescending(x => x.Ad.ActiveVariationCount),
            WinningAdsSortBy.StartDate => scored.OrderByDescending(x => x.Ad.StartDate),
            _ => scored.OrderByDescending(x => x.Score.TotalScore),
        };

        return ordered
            .ThenByDescending(x => x.Ad.RunningDays)
            .Take(query.Top)
            .ToList();
    }
}
