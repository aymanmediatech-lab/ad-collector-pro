using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Searches;

/// <inheritdoc cref="ISearchQueryService" />
public sealed class SearchQueryService : ISearchQueryService
{
    private readonly ISearchJobRepository _searchJobRepository;
    private readonly ISavedCreativeRepository _savedCreativeRepository;
    private readonly IWinningScoreCalculator _winningScoreCalculator;

    public SearchQueryService(
        ISearchJobRepository searchJobRepository,
        ISavedCreativeRepository savedCreativeRepository,
        IWinningScoreCalculator winningScoreCalculator)
    {
        _searchJobRepository = searchJobRepository;
        _savedCreativeRepository = savedCreativeRepository;
        _winningScoreCalculator = winningScoreCalculator;
    }

    public async Task<SearchJobDto?> GetByIdAsync(Guid searchJobId, CancellationToken cancellationToken = default)
    {
        var job = await _searchJobRepository.GetByIdAsync(searchJobId, cancellationToken);
        return job is null ? null : MapToDto(job);
    }

    public async Task<IReadOnlyList<WinningAdDto>?> GetWinningAdsAsync(Guid searchJobId, WinningAdsQuery query, CancellationToken cancellationToken = default)
    {
        var job = await _searchJobRepository.GetByIdWithAdsAsync(searchJobId, cancellationToken);
        if (job is null)
            return null;

        var ranked = WinningAdsRanker.Rank(job.Ads, _winningScoreCalculator, query);

        var savedAdIds = await _savedCreativeRepository.GetSavedAdIdsAsync(
            ranked.Select(x => x.Ad.Id).ToList(), cancellationToken);

        return ranked
            .Select(x => WinningAdMapper.ToDto(x.Ad, x.Score, savedAdIds.Contains(x.Ad.Id)))
            .ToList();
    }

    private static SearchJobDto MapToDto(SearchJob job) => new(
        job.Id,
        job.RawInput,
        job.InputType,
        job.CountryCodes,
        job.Status,
        job.ErrorMessage,
        job.TotalAdsFound,
        job.Advertiser is null
            ? null
            : new AdvertiserSummaryDto(
                job.Advertiser.Id,
                job.Advertiser.MetaPageId,
                job.Advertiser.PageName,
                job.Advertiser.PageUrl,
                job.Advertiser.InstagramHandle,
                job.Advertiser.Country),
        job.CreatedAt,
        job.StartedAt,
        job.CompletedAt,
        IsCached: false,
        LastUpdatedUtc: job.CompletedAt);
}
