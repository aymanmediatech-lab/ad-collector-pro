using AdCollectorPro.Application.Scoring;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Unit tests for the WinningScore formula (project §4 / §16):
///
///     WinningScore = DurationScore * 0.60 + ScaleProxyScore * 0.40
///
/// Uses the default WinningScoreOptions throughout (60-day threshold,
/// 180-day duration cap, 15-variation cap, 60/40 weights) unless a test
/// explicitly exercises custom configuration.
/// </summary>
public class WinningScoreCalculatorTests
{
    private static WinningScoreCalculator CreateCalculator(WinningScoreOptions? options = null)
    {
        options ??= new WinningScoreOptions();
        return new WinningScoreCalculator(Options.Create(options));
    }

    [Fact]
    public void Calculate_ZeroInputs_ReturnsZeroScoreAndNotQualifying()
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 0, ActiveVariationCount: 0));

        result.TotalScore.Should().Be(0m);
        result.DurationScore.Should().Be(0m);
        result.ScaleProxyScore.Should().Be(0m);
        result.IsQualifyingCandidate.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(59, false)]
    [InlineData(60, true)]
    [InlineData(61, true)]
    [InlineData(200, true)]
    public void Calculate_IsQualifyingCandidate_ReflectsSixtyDayThreshold(int runningDays, bool expectedQualifying)
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(runningDays, ActiveVariationCount: 5));

        result.IsQualifyingCandidate.Should().Be(expectedQualifying);
    }

    [Fact]
    public void Calculate_AtHalfOfBothNormalizationCaps_ComputesExactWeightedScore()
    {
        // 90 days = half of the 180-day cap -> DurationScore = 50.
        // 15 variations = the full 15-variation cap -> ScaleProxyScore = 100.
        // Total = 50 * 0.60 + 100 * 0.40 = 30 + 40 = 70.
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 90, ActiveVariationCount: 15));

        result.DurationScore.Should().Be(50.00m);
        result.ScaleProxyScore.Should().Be(100.00m);
        result.TotalScore.Should().Be(70.00m);
        result.IsQualifyingCandidate.Should().BeTrue();
    }

    [Fact]
    public void Calculate_BelowThresholdWithCleanFractions_ComputesExactWeightedScore()
    {
        // 45 days = 1/4 of the 180-day cap -> DurationScore = 25.
        // 3 variations = 1/5 of the 15-variation cap -> ScaleProxyScore = 20.
        // Total = 25 * 0.60 + 20 * 0.40 = 15 + 8 = 23.
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 45, ActiveVariationCount: 3));

        result.DurationScore.Should().Be(25.00m);
        result.ScaleProxyScore.Should().Be(20.00m);
        result.TotalScore.Should().Be(23.00m);
        result.IsQualifyingCandidate.Should().BeFalse();
    }

    [Theory]
    [InlineData(180)]   // exactly at the cap
    [InlineData(365)]   // well beyond the cap
    [InlineData(5000)]  // extreme outlier, must still clamp
    public void Calculate_RunningDaysAtOrAboveCap_ClampsDurationScoreToOneHundred(int runningDays)
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(runningDays, ActiveVariationCount: 0));

        result.DurationScore.Should().Be(100.00m);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(50)]
    [InlineData(1000)]
    public void Calculate_ActiveVariationCountAtOrAboveCap_ClampsScaleProxyScoreToOneHundred(int variationCount)
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 0, ActiveVariationCount: variationCount));

        result.ScaleProxyScore.Should().Be(100.00m);
    }

    [Fact]
    public void Calculate_TotalScore_NeverExceedsOneHundred()
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: int.MaxValue / 2, ActiveVariationCount: int.MaxValue / 2));

        result.TotalScore.Should().Be(100.00m);
    }

    [Fact]
    public void Calculate_NegativeRunningDays_ThrowsArgumentOutOfRangeException()
    {
        var sut = CreateCalculator();

        var act = () => sut.Calculate(new AdScoringInput(RunningDays: -1, ActiveVariationCount: 1));

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Calculate_NegativeActiveVariationCount_ThrowsArgumentOutOfRangeException()
    {
        var sut = CreateCalculator();

        var act = () => sut.Calculate(new AdScoringInput(RunningDays: 10, ActiveVariationCount: -1));

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Calculate_QualifyingAd_SignalsMentionLongRunning()
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 143, ActiveVariationCount: 12));

        result.Signals.Should().Contain(s => s.Contains("Long-running", StringComparison.OrdinalIgnoreCase));
        result.Signals.Should().Contain(s => s.Contains("variations", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Calculate_NonQualifyingAd_SignalsMentionBelowThreshold()
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 10, ActiveVariationCount: 1));

        result.Signals.Should().Contain(s => s.Contains("Below duration threshold", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Calculate_HighDurationScore_AddsHighDurationSignal()
    {
        var sut = CreateCalculator();

        // 180 days -> DurationScore 100, well above the 80-point "high" callout.
        var result = sut.Calculate(new AdScoringInput(RunningDays: 180, ActiveVariationCount: 0));

        result.Signals.Should().Contain("High duration signal.");
    }

    [Fact]
    public void Calculate_HighScaleProxyScore_AddsHighScaleSignal()
    {
        var sut = CreateCalculator();

        var result = sut.Calculate(new AdScoringInput(RunningDays: 0, ActiveVariationCount: 15));

        result.Signals.Should().Contain("High scale signal.");
    }

    [Fact]
    public void Calculate_WithCustomWeightsAndCaps_RespectsConfiguration()
    {
        // Flip the default emphasis: scale proxy weighted higher than duration,
        // with tighter normalization caps than the defaults.
        var options = new WinningScoreOptions
        {
            MinimumQualifyingDays = 30,
            DurationNormalizationCapDays = 60,
            VariationNormalizationCap = 10,
            DurationWeight = 0.40m,
            ScaleProxyWeight = 0.60m
        };
        var sut = CreateCalculator(options);

        // 30 days = half of the 60-day cap -> DurationScore = 50.
        // 10 variations = the full 10-variation cap -> ScaleProxyScore = 100.
        // Total = 50 * 0.40 + 100 * 0.60 = 20 + 60 = 80.
        var result = sut.Calculate(new AdScoringInput(RunningDays: 30, ActiveVariationCount: 10));

        result.DurationScore.Should().Be(50.00m);
        result.ScaleProxyScore.Should().Be(100.00m);
        result.TotalScore.Should().Be(80.00m);
        result.IsQualifyingCandidate.Should().BeTrue(); // 30 >= custom 30-day threshold
    }

    [Fact]
    public void Constructor_WithInvalidOptions_ThrowsImmediately()
    {
        // Weights don't sum to 1.0 -> should fail fast at construction,
        // not silently produce a wrong score later.
        var invalidOptions = new WinningScoreOptions
        {
            DurationWeight = 0.9m,
            ScaleProxyWeight = 0.9m
        };

        var act = () => new WinningScoreCalculator(Options.Create(invalidOptions));

        act.Should().Throw<InvalidOperationException>();
    }
}
