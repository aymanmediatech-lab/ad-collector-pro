using AdCollectorPro.Domain.Enums;

namespace AdCollectorPro.Application.Searches;

/// <summary>
/// A single ranked "potential winning creative" (project §3 item 7, §19).
/// DurationScore/ScaleProxyScore/Signals are recomputed at read time from
/// IWinningScoreCalculator (not persisted) so the "why it ranked" breakdown
/// can never drift out of sync with the formula that produced WinningScore.
/// </summary>
public sealed record WinningAdDto(
    Guid Id,
    string MetaAdArchiveId,
    string AdLibraryUrl,
    CreativeType CreativeType,
    string? PrimaryText,
    string? Headline,
    string? Description,
    string? CallToAction,
    string? MediaUrl,
    string? ThumbnailUrl,
    string? LandingPageUrl,
    string? Country,
    AdPlatform Platforms,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsActive,
    int RunningDays,
    int ActiveVariationCount,
    decimal WinningScore,
    decimal DurationScore,
    decimal ScaleProxyScore,
    IReadOnlyList<string> Signals,
    bool IsSaved);
