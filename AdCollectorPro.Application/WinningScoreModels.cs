namespace AdCollectorPro.Application.Scoring;

/// <summary>
/// The minimal, purely observable inputs the scorer needs. Deliberately
/// decoupled from the Ad entity so this service is easy to unit test and
/// doesn't force the Application layer to depend on EF-tracked entities.
/// </summary>
public sealed record AdScoringInput(
    int RunningDays,
    int ActiveVariationCount);

/// <summary>
/// Explainable output of the scoring calculation — the raw 0-100 score plus
/// enough of the breakdown to show the user *why* an ad ranked where it did
/// (project §19: "Users should understand WHY an ad ranked highly.").
/// </summary>
public sealed record WinningScoreResult(
    decimal TotalScore,
    decimal DurationScore,
    decimal ScaleProxyScore,
    bool IsQualifyingCandidate,
    IReadOnlyList<string> Signals);
