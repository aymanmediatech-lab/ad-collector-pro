namespace AdCollectorPro.Application.Scoring;

/// <summary>
/// Configurable knobs for the winning-score formula, bound from
/// appsettings.json (section "WinningScore") via IOptions&lt;WinningScoreOptions&gt;.
/// Lets the formula evolve (new caps, new weights, future signals) without
/// redeploying code or touching the calculator itself for simple tuning.
/// </summary>
public class WinningScoreOptions
{
    public const string SectionName = "WinningScore";

    /// <summary>Minimum running days for an ad to qualify as a candidate.</summary>
    public int MinimumQualifyingDays { get; set; } = WinningCreativeRules.MinimumRunningDays;

    /// <summary>Running-days value at which the duration score maxes out at 100.</summary>
    public int DurationNormalizationCapDays { get; set; } = WinningCreativeRules.DefaultDurationNormalizationCapDays;

    /// <summary>Active-variation count at which the scale-proxy score maxes out at 100.</summary>
    public int VariationNormalizationCap { get; set; } = WinningCreativeRules.DefaultVariationNormalizationCap;

    /// <summary>Weight applied to the duration score (0-1).</summary>
    public decimal DurationWeight { get; set; } = WinningCreativeRules.DefaultDurationWeight;

    /// <summary>Weight applied to the scale-proxy score (0-1).</summary>
    public decimal ScaleProxyWeight { get; set; } = WinningCreativeRules.DefaultScaleProxyWeight;

    /// <summary>
    /// Throws if the configuration is internally inconsistent. Call this at
    /// startup (e.g. via IValidateOptions or eagerly in DI registration) so
    /// a bad appsettings value fails fast instead of silently mis-scoring ads.
    /// </summary>
    public void Validate()
    {
        if (MinimumQualifyingDays < 0)
            throw new InvalidOperationException($"{nameof(MinimumQualifyingDays)} cannot be negative.");
        if (DurationNormalizationCapDays <= 0)
            throw new InvalidOperationException($"{nameof(DurationNormalizationCapDays)} must be positive.");
        if (VariationNormalizationCap <= 0)
            throw new InvalidOperationException($"{nameof(VariationNormalizationCap)} must be positive.");
        if (DurationWeight is < 0 or > 1)
            throw new InvalidOperationException($"{nameof(DurationWeight)} must be between 0 and 1.");
        if (ScaleProxyWeight is < 0 or > 1)
            throw new InvalidOperationException($"{nameof(ScaleProxyWeight)} must be between 0 and 1.");
        if (Math.Abs(DurationWeight + ScaleProxyWeight - 1m) > 0.0001m)
            throw new InvalidOperationException("DurationWeight and ScaleProxyWeight must sum to 1.0.");
    }
}
