namespace AdCollectorPro.Application.Ads;

/// <summary>Save/unsave a creative for later review, and list what's saved (project §3 item 8).</summary>
public interface ISavedCreativesService
{
    /// <summary>Idempotent: saving an already-saved ad is a no-op. Returns false when the ad doesn't exist.</summary>
    Task<bool> SaveAsync(Guid adId, CancellationToken cancellationToken = default);

    /// <summary>Idempotent: unsaving an ad that isn't saved is a no-op. Returns false when the ad doesn't exist.</summary>
    Task<bool> UnsaveAsync(Guid adId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SavedAdDto>> GetSavedAsync(CancellationToken cancellationToken = default);
}
