namespace AdCollectorPro.Application.Scoring;

/// <summary>
/// Dedicated, swappable scoring abstraction (project §4). All "what makes an
/// ad a winner" logic lives behind this interface so the formula can evolve
/// (new signals, different weights) without touching callers.
/// </summary>
public interface IWinningScoreCalculator
{
    WinningScoreResult Calculate(AdScoringInput input);
}
