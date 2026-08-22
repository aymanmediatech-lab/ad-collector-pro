namespace AdCollectorPro.Domain.Entities;

/// <summary>
/// A user's bookmark of an <see cref="Ad"/> for later review (project §3
/// item 8, §11). Modeled as its own row (not a boolean flag on Ad) so it
/// carries its own timestamp and can later scope to a specific user/
/// workspace without reshaping the Ad entity.
///
/// No authentication exists yet (project §14/§28 — auth is a later
/// milestone), so for now a save is global: one row per Ad, enforced by a
/// unique index on AdId. Once auth lands, add SavedByUserId to the unique
/// key instead of removing this type.
/// </summary>
public class SavedCreative
{
    public Guid Id { get; private set; }

    public Guid AdId { get; private set; }
    public Ad Ad { get; private set; } = default!;

    /// <summary>Owning user, once authentication exists. Nullable for now, same pattern as SearchJob.RequestedByUserId.</summary>
    public Guid? SavedByUserId { get; private set; }

    public DateTime SavedAt { get; private set; }

    private SavedCreative() { }

    public SavedCreative(Guid adId, Guid? savedByUserId = null)
    {
        Id = Guid.NewGuid();
        AdId = adId;
        SavedByUserId = savedByUserId;
        SavedAt = DateTime.UtcNow;
    }
}
