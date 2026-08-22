namespace AdCollectorPro.Application.Scoring;

/// <summary>
/// Centralized business constants for the winning-creative concept. Keep
/// every magic number that defines "what counts as a winner" here rather
/// than scattered through services (project §17).
/// </summary>
public static class WinningCreativeRules
{
    /// <summary>
    /// An ad must have run at least this many days to qualify as a
    /// potential winning creative candidate (project §4).
    /// </summary>
    public const int MinimumRunningDays = 60;

    /// <summary>
    /// Default cap used to normalize RunningDays into a 0-100 duration
    /// score. Ads running longer than this are treated as maxed out on the
    /// duration signal. Configurable via WinningScoreOptions.
    /// </summary>
    public const int DefaultDurationNormalizationCapDays = 180;

    /// <summary>
    /// Default cap used to normalize ActiveVariationCount into a 0-100
    /// scale-proxy score. Configurable via WinningScoreOptions.
    /// </summary>
    public const int DefaultVariationNormalizationCap = 15;

    /// <summary>
    /// Default relative weight of the duration signal in the overall
    /// Winning Score (project §4 — 0.60 duration / 0.40 scale proxy).
    /// </summary>
    public const decimal DefaultDurationWeight = 0.60m;

    /// <summary>
    /// Default relative weight of the scale-proxy (active variations)
    /// signal in the overall Winning Score.
    /// </summary>
    public const decimal DefaultScaleProxyWeight = 0.40m;
}
