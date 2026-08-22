using AdCollectorPro.Application.Scoring;
using AdCollectorPro.Application.Searches;
using AdCollectorPro.Domain.Entities;
using AdCollectorPro.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for WinningAdsRanker -- the filter/sort logic behind the
/// results grid's Min Days / Media Type / Sort By controls (project item 1).
/// </summary>
public class WinningAdsRankerTests
{
    private static readonly IWinningScoreCalculator Calculator = new WinningScoreCalculator(Options.Create(new WinningScoreOptions()));
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    private static Ad CreateAd(int runningDays, int activeVariationCount = 1, CreativeType creativeType = CreativeType.Image, DateOnly? startDate = null)
    {
        var ad = new Ad(
            advertiserId: Guid.NewGuid(),
            metaAdArchiveId: $"test-{Guid.NewGuid():N}",
            adLibraryUrl: "https://www.facebook.com/ads/library/?id=test",
            creativeType: creativeType,
            startDate: startDate ?? Today.AddDays(-runningDays),
            status: AdStatus.Active,
            platforms: AdPlatform.Facebook);

        ad.SetActiveVariationCount(activeVariationCount);
        return ad;
    }

    [Fact]
    public void Rank_MinRunningDaysZero_IncludesEveryAd()
    {
        var ads = new[] { CreateAd(0), CreateAd(5), CreateAd(200) };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0));

        result.Should().HaveCount(3);
    }

    [Fact]
    public void Rank_MinRunningDaysSixty_ExcludesAdsBelowThreshold()
    {
        var ads = new[] { CreateAd(10), CreateAd(59), CreateAd(60), CreateAd(200) };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 60));

        result.Should().HaveCount(2);
        result.Should().OnlyContain(x => x.Ad.RunningDays >= 60);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(14)]
    [InlineData(30)]
    public void Rank_IntermediateMinDaysThresholds_FilterCorrectly(int minDays)
    {
        var ads = new[] { CreateAd(minDays - 1), CreateAd(minDays), CreateAd(minDays + 1) };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: minDays));

        result.Should().HaveCount(2);
    }

    [Fact]
    public void Rank_MediaTypeVideo_ReturnsOnlyVideos()
    {
        var ads = new[]
        {
            CreateAd(100, creativeType: CreativeType.Video),
            CreateAd(100, creativeType: CreativeType.Image),
            CreateAd(100, creativeType: CreativeType.Carousel),
        };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0, MediaType: MediaTypeFilter.Video));

        result.Should().ContainSingle();
        result[0].Ad.CreativeType.Should().Be(CreativeType.Video);
    }

    [Fact]
    public void Rank_MediaTypeImage_ReturnsOnlyImages()
    {
        var ads = new[]
        {
            CreateAd(100, creativeType: CreativeType.Video),
            CreateAd(100, creativeType: CreativeType.Image),
        };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0, MediaType: MediaTypeFilter.Image));

        result.Should().ContainSingle();
        result[0].Ad.CreativeType.Should().Be(CreativeType.Image);
    }

    [Fact]
    public void Rank_SortByRunningDays_OrdersLongestFirst()
    {
        var ads = new[] { CreateAd(10), CreateAd(300), CreateAd(100) };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0, SortBy: WinningAdsSortBy.RunningDays));

        result.Select(x => x.Ad.RunningDays).Should().BeInDescendingOrder();
        result[0].Ad.RunningDays.Should().Be(300);
    }

    [Fact]
    public void Rank_SortByActiveVariationCount_OrdersMostVariationsFirst()
    {
        var ads = new[] { CreateAd(100, activeVariationCount: 2), CreateAd(100, activeVariationCount: 20), CreateAd(100, activeVariationCount: 5) };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0, SortBy: WinningAdsSortBy.ActiveVariationCount));

        result[0].Ad.ActiveVariationCount.Should().Be(20);
    }

    [Fact]
    public void Rank_SortByStartDate_OrdersNewestFirst()
    {
        var ads = new[]
        {
            CreateAd(0, startDate: Today.AddDays(-100)),
            CreateAd(0, startDate: Today.AddDays(-1)),
            CreateAd(0, startDate: Today.AddDays(-50)),
        };

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0, SortBy: WinningAdsSortBy.StartDate));

        result[0].Ad.StartDate.Should().Be(Today.AddDays(-1));
    }

    [Fact]
    public void Rank_DefaultSort_OrdersByWinningScoreDescending()
    {
        var lowScore = CreateAd(runningDays: 10, activeVariationCount: 1);
        var highScore = CreateAd(runningDays: 200, activeVariationCount: 20);

        var result = WinningAdsRanker.Rank([lowScore, highScore], Calculator, new WinningAdsQuery(Top: 10, MinRunningDays: 0));

        result[0].Ad.Should().Be(highScore);
        result.Select(x => x.Score.TotalScore).Should().BeInDescendingOrder();
    }

    [Fact]
    public void Rank_RespectsTopCap()
    {
        var ads = Enumerable.Range(1, 5).Select(_ => CreateAd(100)).ToList();

        var result = WinningAdsRanker.Rank(ads, Calculator, new WinningAdsQuery(Top: 2, MinRunningDays: 0));

        result.Should().HaveCount(2);
    }
}
