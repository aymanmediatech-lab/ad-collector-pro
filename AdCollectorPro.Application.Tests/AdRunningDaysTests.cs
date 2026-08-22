using AdCollectorPro.Domain.Entities;
using AdCollectorPro.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for Ad.RunningDays and the related status/score guard clauses
/// on the Domain entity (project §16 — running-duration calculation is a
/// core business rule and must be independently testable).
/// </summary>
public class AdRunningDaysTests
{
    private static Ad CreateAd(DateOnly startDate, AdStatus status = AdStatus.Active) =>
        new(
            advertiserId: Guid.NewGuid(),
            metaAdArchiveId: $"test-{Guid.NewGuid():N}",
            adLibraryUrl: "https://www.facebook.com/ads/library/?id=test",
            creativeType: CreativeType.Image,
            startDate: startDate,
            status: status,
            platforms: AdPlatform.Facebook);

    [Fact]
    public void RunningDays_ForActiveAdWithNoEndDate_ComputesFromStartDateToToday()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startDate = today.AddDays(-143);
        var ad = CreateAd(startDate);

        ad.RunningDays.Should().Be(143);
    }

    [Fact]
    public void RunningDays_ForAdStartingToday_ReturnsZero()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var ad = CreateAd(today);

        ad.RunningDays.Should().Be(0);
    }

    [Fact]
    public void RunningDays_ForEndedAd_ComputesFromStartDateToEndDate_NotToToday()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startDate = today.AddDays(-160);
        var endDate = today.AddDays(-20);
        var ad = CreateAd(startDate, AdStatus.Inactive);

        ad.UpdateStatus(AdStatus.Inactive, endDate);

        // Ran for 140 days total (day -160 to day -20), regardless of how
        // long ago it actually ended.
        ad.RunningDays.Should().Be(140);
    }

    [Fact]
    public void RunningDays_NeverNegative_EvenIfEndDatePrecedesStartDate()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var ad = CreateAd(today);

        // Defensive case: a data-quality issue from an upstream provider
        // should never surface as a negative running-day count.
        ad.UpdateStatus(AdStatus.Inactive, today.AddDays(-5));

        ad.RunningDays.Should().Be(0);
    }

    [Theory]
    [InlineData(AdStatus.Active, true)]
    [InlineData(AdStatus.Inactive, false)]
    [InlineData(AdStatus.Unknown, false)]
    public void IsActive_ReflectsStatus(AdStatus status, bool expectedIsActive)
    {
        var ad = CreateAd(DateOnly.FromDateTime(DateTime.UtcNow), status);

        ad.IsActive.Should().Be(expectedIsActive);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void ApplyWinningScore_OutOfZeroToOneHundredRange_Throws(double score)
    {
        var ad = CreateAd(DateOnly.FromDateTime(DateTime.UtcNow));

        var act = () => ad.ApplyWinningScore((decimal)score);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(70.5)]
    public void ApplyWinningScore_WithinRange_SetsScore(double score)
    {
        var ad = CreateAd(DateOnly.FromDateTime(DateTime.UtcNow));

        ad.ApplyWinningScore((decimal)score);

        ad.WinningScore.Should().Be((decimal)score);
    }

    [Fact]
    public void SetActiveVariationCount_LessThanOne_Throws()
    {
        var ad = CreateAd(DateOnly.FromDateTime(DateTime.UtcNow));

        var act = () => ad.SetActiveVariationCount(0);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void SetActiveVariationCount_ValidValue_UpdatesCount()
    {
        var ad = CreateAd(DateOnly.FromDateTime(DateTime.UtcNow));

        ad.SetActiveVariationCount(12);

        ad.ActiveVariationCount.Should().Be(12);
    }
}
