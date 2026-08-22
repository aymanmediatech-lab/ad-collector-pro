using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AdCollectorPro.Application.Searches;

/// <inheritdoc cref="ISearchOrchestrator" />
public sealed class SearchOrchestrator : ISearchOrchestrator
{
    private readonly IAdDataProvider _adDataProvider;
    private readonly IAdvertiserRepository _advertiserRepository;
    private readonly ISearchJobRepository _searchJobRepository;
    private readonly IAdRepository _adRepository;
    private readonly IWinningScoreCalculator _winningScoreCalculator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOptions<SearchCacheOptions> _searchCacheOptions;
    private readonly ILogger<SearchOrchestrator> _logger;

    public SearchOrchestrator(
        IAdDataProvider adDataProvider,
        IAdvertiserRepository advertiserRepository,
        ISearchJobRepository searchJobRepository,
        IAdRepository adRepository,
        IWinningScoreCalculator winningScoreCalculator,
        IUnitOfWork unitOfWork,
        IOptions<SearchCacheOptions> searchCacheOptions,
        ILogger<SearchOrchestrator> logger)
    {
        _adDataProvider = adDataProvider;
        _advertiserRepository = advertiserRepository;
        _searchJobRepository = searchJobRepository;
        _adRepository = adRepository;
        _winningScoreCalculator = winningScoreCalculator;
        _unitOfWork = unitOfWork;
        _searchCacheOptions = searchCacheOptions;
        _logger = logger;
    }

    public async Task<SearchExecutionResult> ExecuteAsync(
        string rawInput,
        string? countryScope = null,
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            throw new ArgumentException("rawInput is required.", nameof(rawInput));

        var countryCodes = CountryScopes.Resolve(countryScope);
        var countryCodesValue = countryCodes is { Count: > 0 } ? string.Join(',', countryCodes) : string.Empty;

        if (!forceRefresh)
        {
            var cachedJob = await TryGetCachedJobAsync(rawInput, countryCodesValue, cancellationToken);
            if (cachedJob is not null)
            {
                _logger.LogInformation(
                    "Search cache hit for '{RawInput}' ({CountryCodes}) -- reusing job {SearchJobId} completed at {CompletedAt}, no provider call made.",
                    rawInput, countryCodesValue, cachedJob.Id, cachedJob.CompletedAt);
                return new SearchExecutionResult(cachedJob.Id, IsCached: true);
            }
        }

        var job = new SearchJob(rawInput, SearchInputClassifier.Classify(rawInput), countryCodes);

        // Persist the Pending job first so it's visible via GET even if
        // collection fails immediately after.
        await _searchJobRepository.AddAsync(job, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        job.Start();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            await CollectAndScoreAsync(job, rawInput, countryCodes, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Search job {SearchJobId} failed while collecting ads for '{RawInput}'.", job.Id, rawInput);
            job.Fail(ex.Message);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return new SearchExecutionResult(job.Id, IsCached: false);
    }

    /// <summary>
    /// Smart caching / quota protection: a completed job for the same
    /// normalized query (trimmed, case-insensitive) and exact country scope,
    /// completed within the configured TTL, is served instead of spending a
    /// third-party provider credit.
    /// </summary>
    private async Task<SearchJob?> TryGetCachedJobAsync(string rawInput, string countryCodesValue, CancellationToken cancellationToken)
    {
        var normalizedRawInput = rawInput.Trim().ToLowerInvariant();
        var sinceUtc = DateTime.UtcNow.AddHours(-_searchCacheOptions.Value.TtlHours);

        return await _searchJobRepository.FindRecentCompletedAsync(normalizedRawInput, countryCodesValue, sinceUtc, cancellationToken);
    }

    private async Task CollectAndScoreAsync(SearchJob job, string rawInput, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken)
    {
        var resolved = await _adDataProvider.ResolveAdvertiserAsync(rawInput, countryCodes, cancellationToken);
        if (resolved is null)
        {
            job.Fail($"No advertiser found for '{rawInput}'.");
            return;
        }

        var advertiser = await _advertiserRepository.GetByMetaPageIdAsync(resolved.MetaPageId, cancellationToken);
        if (advertiser is null)
        {
            advertiser = new Advertiser(resolved.MetaPageId, resolved.PageName, resolved.PageUrl, resolved.InstagramHandle, resolved.Country);
            await _advertiserRepository.AddAsync(advertiser, cancellationToken);
        }
        else
        {
            advertiser.UpdateProfile(resolved.PageName, resolved.PageUrl, resolved.InstagramHandle, resolved.Country);
        }

        job.ResolveAdvertiser(advertiser.Id);

        var collectedAds = await _adDataProvider.GetAdsAsync(resolved.MetaPageId, countryCodes, cancellationToken);

        foreach (var collected in collectedAds)
        {
            // Same physical ad re-collected on a later job updates the
            // existing row instead of creating a duplicate (project §11).
            var ad = advertiser.Ads.FirstOrDefault(a => a.MetaAdArchiveId == collected.MetaAdArchiveId);

            if (ad is null)
            {
                ad = new Ad(
                    advertiser.Id,
                    collected.MetaAdArchiveId,
                    collected.AdLibraryUrl,
                    collected.CreativeType,
                    collected.StartDate,
                    collected.Status,
                    collected.Platforms,
                    collected.Country);

                await _adRepository.AddAsync(ad, cancellationToken);
            }

            ad.UpdateCreative(
                collected.PrimaryText,
                collected.Headline,
                collected.Description,
                collected.CallToAction,
                collected.MediaUrl,
                collected.ThumbnailUrl,
                collected.LandingPageUrl);

            ad.UpdateStatus(collected.Status, collected.EndDate);
            ad.SetActiveVariationCount(Math.Max(1, collected.ActiveVariationCount));
            ad.AttachToSearchJob(job.Id);

            var score = _winningScoreCalculator.Calculate(new AdScoringInput(ad.RunningDays, ad.ActiveVariationCount));
            ad.ApplyWinningScore(score.TotalScore);
        }

        job.Complete(collectedAds.Count);
    }
}
