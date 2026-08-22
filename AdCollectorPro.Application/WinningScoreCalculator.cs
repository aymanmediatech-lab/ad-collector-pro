using Microsoft.Extensions.Options;

namespace AdCollectorPro.Application.Scoring;

/// <summary>
/// Default implementation of the winning-score formula described in project
/// §4:
///
///     WinningScore = DurationScore * 0.60 + ScaleProxyScore * 0.40
///
/// Both sub-scores are normalized to a 0-100 scale before weighting so the
/// weights stay meaningful regardless of the underlying units (days vs.
/// variation count). An ad only counts as a qualifying candidate once it
/// clears MinimumQualifyingDays — everything below that still gets a score
/// (useful for "up and coming" views later) but is flagged as not qualifying.
/// </summary>
public sealed class WinningScoreCalculator : IWinningScoreCalculator
{
    private readonly WinningScoreOptions _options;

    public WinningScoreCalculator(IOptions<WinningScoreOptions> options)
    {
        _options = options.Value;
        _options.Validate();
    }

    public WinningScoreResult Calculate(AdScoringInput input)
    {
        if (input.RunningDays < 0)
            throw new ArgumentOutOfRangeException(nameof(input), "RunningDays cannot be negative.");
        if (input.ActiveVariationCount < 0)
            throw new ArgumentOutOfRangeException(nameof(input), "ActiveVariationCount cannot be negative.");

        var durationScore = Normalize(input.RunningDays, _options.DurationNormalizationCapDays);
        var scaleProxyScore = Normalize(input.ActiveVariationCount, _options.VariationNormalizationCap);

        var totalScore = (durationScore * _options.DurationWeight) + (scaleProxyScore * _options.ScaleProxyWeight);
        totalScore = Math.Round(totalScore, 2, MidpointRounding.AwayFromZero);

        var isQualifying = input.RunningDays >= _options.MinimumQualifyingDays;

        var signals = BuildSignalExplanations(input, durationScore, scaleProxyScore, isQualifying);

        return new WinningScoreResult(
            TotalScore: totalScore,
            DurationScore: durationScore,
            ScaleProxyScore: scaleProxyScore,
            IsQualifyingCandidate: isQualifying,
            Signals: signals);
    }

    /// <summary>
    /// Maps a raw value into a 0-100 range using a linear cap: anything at
    /// or above <paramref name="cap"/> scores 100, 0 stays 0, everything
    /// else scales linearly. Simple and explainable on purpose — this is
    /// the piece most likely to be swapped for a curve later (project §4).
    /// </summary>
    private static decimal Normalize(int value, int cap)
    {
        if (cap <= 0) return 0m;
        var ratio = Math.Min((decimal)value / cap, 1m);
        return Math.Round(ratio * 100m, 2, MidpointRounding.AwayFromZero);
    }

    private List<string> BuildSignalExplanations(AdScoringInput input, decimal durationScore, decimal scaleProxyScore, bool isQualifying)
    {
        var signals = new List<string>();

        signals.Add(isQualifying
            ? $"Long-running: active for {input.RunningDays} days (>= {_options.MinimumQualifyingDays}-day threshold)."
            : $"Below duration threshold: {input.RunningDays} of {_options.MinimumQualifyingDays} days required.");

        signals.Add(input.ActiveVariationCount > 1
            ? $"Scale proxy: {input.ActiveVariationCount} active variations detected."
            : "Scale proxy: no additional active variations detected.");

        if (durationScore >= 80) signals.Add("High duration signal.");
        if (scaleProxyScore >= 80) signals.Add("High scale signal.");

        return signals;
    }
}
