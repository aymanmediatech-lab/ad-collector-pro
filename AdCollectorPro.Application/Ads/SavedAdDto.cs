using AdCollectorPro.Application.Searches;

namespace AdCollectorPro.Application.Ads;

/// <summary>One row in the Saved Ads view (project §3 item 10) -- a saved ad plus which advertiser/page it belongs to.</summary>
public sealed record SavedAdDto(
    Guid SavedCreativeId,
    DateTime SavedAt,
    AdvertiserSummaryDto Advertiser,
    WinningAdDto Ad);
