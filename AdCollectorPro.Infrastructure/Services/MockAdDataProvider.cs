using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Application.Common.Models;
using AdCollectorPro.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace AdCollectorPro.Infrastructure.Services;

/// <summary>
/// Deterministic, in-memory <see cref="IAdDataProvider"/> used for local
/// development and automated tests (project §8/§16 — business logic and
/// tests must not depend on live Meta scraping). Returns a fixed, realistic
/// dataset: a mix of ads below the 60-day winning threshold, ads well past
/// it, and a couple of high-variation-count ads to exercise the scale-proxy
/// signal in WinningScoreCalculator end-to-end.
///
/// Swap this for a real provider (e.g. MetaAdLibraryProvider) purely via DI
/// registration — nothing else in the app needs to change.
/// </summary>
public sealed class MockAdDataProvider : IAdDataProvider
{
    private readonly ILogger<MockAdDataProvider> _logger;

    public string ProviderName => "Mock";

    public MockAdDataProvider(ILogger<MockAdDataProvider> logger)
    {
        _logger = logger;
    }

    public async Task<CollectedAdvertiser?> ResolveAdvertiserAsync(string rawInput, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            throw new ArgumentException("rawInput is required.", nameof(rawInput));

        // Simulate network/browser-automation latency so calling code
        // exercises real async behavior instead of always completing synchronously.
        await Task.Delay(TimeSpan.FromMilliseconds(150), cancellationToken);

        // A recognizable "not found" case so resolver-failure paths are
        // testable without depending on Meta at all.
        if (rawInput.Contains("notfound", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("Mock provider found no advertiser for input '{RawInput}'.", rawInput);
            return null;
        }

        _logger.LogInformation("Mock provider resolved input '{RawInput}' to canned advertiser.", rawInput);

        return new CollectedAdvertiser(
            MetaPageId: "mock-page-100200300",
            PageName: "TechGear Hub",
            PageUrl: "https://www.facebook.com/techgearhub",
            InstagramHandle: "techgearhub",
            Country: "US");
    }

    public async Task<IReadOnlyList<CollectedAd>> GetAdsAsync(string metaPageId, IReadOnlyList<string> countryCodes, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(metaPageId))
            throw new ArgumentException("metaPageId is required.", nameof(metaPageId));

        await Task.Delay(TimeSpan.FromMilliseconds(250), cancellationToken);

        var ads = BuildCannedAds();

        _logger.LogInformation(
            "Mock provider returning {Count} ads for page {MetaPageId}.", ads.Count, metaPageId);

        return ads;
    }

    /// <summary>
    /// Anchored to "today" so RunningDays comes out realistic no matter when
    /// the app runs, while still being a fixed, reviewable dataset.
    /// </summary>
    private static IReadOnlyList<CollectedAd> BuildCannedAds()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return new List<CollectedAd>
        {
            // --- Below the 60-day winning threshold ---------------------
            new(
                MetaAdArchiveId: "mock-ad-0001",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0001",
                CreativeType: CreativeType.Video,
                StartDate: today.AddDays(-5),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Facebook | AdPlatform.Instagram,
                PrimaryText: "Just launched: our new wireless charging stand.",
                Headline: "New Arrival",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0001.mp4",
                ThumbnailUrl: "https://cdn.example.com/mock/ad-0001-thumb.jpg",
                LandingPageUrl: "https://techgearhub.example.com/products/charging-stand",
                Country: "US",
                ActiveVariationCount: 1),

            new(
                MetaAdArchiveId: "mock-ad-0002",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0002",
                CreativeType: CreativeType.Image,
                StartDate: today.AddDays(-18),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Facebook,
                PrimaryText: "Limited-time bundle: earbuds + case.",
                Headline: "Bundle & Save",
                CallToAction: "Learn More",
                MediaUrl: "https://cdn.example.com/mock/ad-0002.jpg",
                LandingPageUrl: "https://techgearhub.example.com/products/earbuds-bundle",
                Country: "US",
                ActiveVariationCount: 2),

            new(
                MetaAdArchiveId: "mock-ad-0003",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0003",
                CreativeType: CreativeType.Carousel,
                StartDate: today.AddDays(-42),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Instagram,
                PrimaryText: "Swipe to see all 4 colors.",
                Headline: "Now in 4 Colors",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0003.jpg",
                LandingPageUrl: "https://techgearhub.example.com/products/phone-case",
                Country: "CA",
                ActiveVariationCount: 3),

            // --- Past the 60-day threshold, modest scale ----------------
            new(
                MetaAdArchiveId: "mock-ad-0004",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0004",
                CreativeType: CreativeType.Video,
                StartDate: today.AddDays(-75),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Facebook | AdPlatform.Instagram | AdPlatform.AudienceNetwork,
                PrimaryText: "The stand that's been selling out every month.",
                Headline: "Customer Favorite",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0004.mp4",
                ThumbnailUrl: "https://cdn.example.com/mock/ad-0004-thumb.jpg",
                LandingPageUrl: "https://techgearhub.example.com/products/charging-stand",
                Country: "US",
                ActiveVariationCount: 4),

            // --- Well past threshold, high scale proxy (candidate winners) ---
            new(
                MetaAdArchiveId: "mock-ad-0005",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0005",
                CreativeType: CreativeType.Video,
                StartDate: today.AddDays(-143),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Facebook | AdPlatform.Instagram,
                PrimaryText: "This is why 40,000+ people switched chargers.",
                Headline: "#1 Rated Charging Stand",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0005.mp4",
                ThumbnailUrl: "https://cdn.example.com/mock/ad-0005-thumb.jpg",
                LandingPageUrl: "https://techgearhub.example.com/products/charging-stand",
                Country: "US",
                ActiveVariationCount: 12),

            new(
                MetaAdArchiveId: "mock-ad-0006",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0006",
                CreativeType: CreativeType.Image,
                StartDate: today.AddDays(-201),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Facebook | AdPlatform.Instagram | AdPlatform.Messenger,
                PrimaryText: "Still running strong after 200+ days.",
                Headline: "Best Seller",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0006.jpg",
                LandingPageUrl: "https://techgearhub.example.com/products/earbuds-bundle",
                Country: "GB",
                ActiveVariationCount: 18),

            new(
                MetaAdArchiveId: "mock-ad-0007",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0007",
                CreativeType: CreativeType.Carousel,
                StartDate: today.AddDays(-97),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Instagram | AdPlatform.Threads,
                PrimaryText: "Every color, every bundle, one carousel.",
                Headline: "See the Full Lineup",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0007.jpg",
                LandingPageUrl: "https://techgearhub.example.com/collections/all",
                Country: "US",
                ActiveVariationCount: 9),

            // --- Long-running but low scale proxy (tests weighting, not just threshold) ---
            new(
                MetaAdArchiveId: "mock-ad-0008",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0008",
                CreativeType: CreativeType.Text,
                StartDate: today.AddDays(-110),
                Status: AdStatus.Active,
                Platforms: AdPlatform.Facebook,
                PrimaryText: "Evergreen brand-awareness copy, unchanged for months.",
                Headline: "About TechGear Hub",
                CallToAction: "Learn More",
                LandingPageUrl: "https://techgearhub.example.com/about",
                Country: "US",
                ActiveVariationCount: 1),

            // --- Inactive/ended ad (exercises EndDate + IsActive=false path) ---
            new(
                MetaAdArchiveId: "mock-ad-0009",
                AdLibraryUrl: "https://www.facebook.com/ads/library/?id=mock-ad-0009",
                CreativeType: CreativeType.Video,
                StartDate: today.AddDays(-160),
                EndDate: today.AddDays(-20),
                Status: AdStatus.Inactive,
                Platforms: AdPlatform.Facebook | AdPlatform.Instagram,
                PrimaryText: "Holiday promo — ended, but ran for 140 days while live.",
                Headline: "Holiday Sale",
                CallToAction: "Shop Now",
                MediaUrl: "https://cdn.example.com/mock/ad-0009.mp4",
                LandingPageUrl: "https://techgearhub.example.com/collections/holiday",
                Country: "US",
                ActiveVariationCount: 6),
        };
    }
}
