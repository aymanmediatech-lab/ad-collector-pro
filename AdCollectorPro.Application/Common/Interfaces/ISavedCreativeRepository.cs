using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Common.Interfaces;

/// <summary>Persistence abstraction for saved-ad bookmarks (project §3 item 8).</summary>
public interface ISavedCreativeRepository
{
    Task<SavedCreative?> GetByAdIdAsync(Guid adId, CancellationToken cancellationToken = default);

    Task AddAsync(SavedCreative savedCreative, CancellationToken cancellationToken = default);

    void Remove(SavedCreative savedCreative);

    /// <summary>
    /// Which of the given ad ids currently have a save record. Used to stamp
    /// IsSaved onto WinningAdDto results without an extra round trip per ad.
    /// </summary>
    Task<HashSet<Guid>> GetSavedAdIdsAsync(IReadOnlyCollection<Guid> adIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// All saved creatives, most recently saved first, with their Ad and the
    /// Ad's Advertiser loaded (the Saved Ads view needs both).
    /// </summary>
    Task<IReadOnlyList<SavedCreative>> GetAllWithAdsAsync(CancellationToken cancellationToken = default);
}
