using AdCollectorPro.Application.Scoring;
using FluentAssertions;
using Xunit;

namespace AdCollectorPro.Application.Tests;

/// <summary>
/// Validates the self-check on WinningScoreOptions so a bad appsettings
/// value (project §4/§17 — configurable, but must fail fast, not silently
/// mis-score ads) is caught immediately rather than surfacing as a subtly
/// wrong WinningScore later.
/// </summary>
public class WinningScoreOptionsTests
{
    [Fact]
    public void Validate_DefaultOptions_DoesNotThrow()
    {
        var options = new WinningScoreOptions();

        var act = () => options.Validate();

        act.Should().NotThrow();
    }

    [Fact]
    public void Validate_NegativeMinimumQualifyingDays_Throws()
    {
        var options = new WinningScoreOptions { MinimumQualifyingDays = -1 };

        var act = () => options.Validate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*MinimumQualifyingDays*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Validate_NonPositiveDurationNormalizationCap_Throws(int cap)
    {
        var options = new WinningScoreOptions { DurationNormalizationCapDays = cap };

        var act = () => options.Validate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*DurationNormalizationCapDays*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Validate_NonPositiveVariationNormalizationCap_Throws(int cap)
    {
        var options = new WinningScoreOptions { VariationNormalizationCap = cap };

        var act = () => options.Validate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*VariationNormalizationCap*");
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    public void Validate_DurationWeightOutOfZeroToOneRange_Throws(double weight)
    {
        var options = new WinningScoreOptions { DurationWeight = (decimal)weight, ScaleProxyWeight = 1 - (decimal)weight };

        var act = () => options.Validate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*DurationWeight*");
    }

    [Fact]
    public void Validate_WeightsDoNotSumToOne_Throws()
    {
        var options = new WinningScoreOptions { DurationWeight = 0.5m, ScaleProxyWeight = 0.6m };

        var act = () => options.Validate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*sum to 1.0*");
    }

    [Fact]
    public void Validate_WeightsSummingToOneWithDifferentSplit_DoesNotThrow()
    {
        var options = new WinningScoreOptions { DurationWeight = 0.25m, ScaleProxyWeight = 0.75m };

        var act = () => options.Validate();

        act.Should().NotThrow();
    }
}
