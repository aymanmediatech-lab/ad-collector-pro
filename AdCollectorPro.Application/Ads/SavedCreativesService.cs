using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Application.Searches;
using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Ads;

/// <inheritdoc cref="ISavedCreativesService" />
public sealed class SavedCreativesService : ISavedCreativesService
{
    private readonly IAdRepository _adRepository;
    private readonly ISavedCreativeRepository _savedCreativeRepository;
    private readonly IWinningScoreCalculator _winningScoreCalculator;
    private readonly IUnitOfWork _unitOfWork;

    public SavedCreativesService(
        IAdRepository adRepository,
        ISavedCreativeRepository savedCreativeRepository,
        IWinningScoreCalculator winningScoreCalculator,
        IUnitOfWork unitOfWork)
    {
        _adRepository = adRepository;
        _savedCreativeRepository = savedCreativeRepository;
        _winningScoreCalculator = winningScoreCalculator;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> SaveAsync(Guid adId, CancellationToken cancellationToken = default)
    {
        var ad = await _adRepository.GetByIdAsync(adId, cancellationToken);
        if (ad is null)
            return false;

        var existing = await _savedCreativeRepository.GetByAdIdAsync(adId, cancellationToken);
        if (existing is null)
        {
            await _savedCreativeRepository.AddAsync(new SavedCreative(adId), cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    public async Task<bool> UnsaveAsync(Guid adId, CancellationToken cancellationToken = default)
    {
        var ad = await _adRepository.GetByIdAsync(adId, cancellationToken);
        if (ad is null)
            return false;

        var existing = await _savedCreativeRepository.GetByAdIdAsync(adId, cancellationToken);
        if (existing is not null)
        {
            _savedCreativeRepository.Remove(existing);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    public async Task<IReadOnlyList<SavedAdDto>> GetSavedAsync(CancellationToken cancellationToken = default)
    {
        var savedCreatives = await _savedCreativeRepository.GetAllWithAdsAsync(cancellationToken);

        return savedCreatives
            .Select(sc =>
            {
                var score = _winningScoreCalculator.Calculate(new AdScoringInput(sc.Ad.RunningDays, sc.Ad.ActiveVariationCount));
                var adDto = WinningAdMapper.ToDto(sc.Ad, score, isSaved: true);
                var advertiser = new AdvertiserSummaryDto(
                    sc.Ad.Advertiser.Id,
                    sc.Ad.Advertiser.MetaPageId,
                    sc.Ad.Advertiser.PageName,
                    sc.Ad.Advertiser.PageUrl,
                    sc.Ad.Advertiser.InstagramHandle,
                    sc.Ad.Advertiser.Country);

                return new SavedAdDto(sc.Id, sc.SavedAt, advertiser, adDto);
            })
            .ToList();
    }
}
