using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction for individual <see cref="Ad"/> rows. Updates to
/// an already-tracked Ad (fetched via <see cref="IAdvertiserRepository"/>)
/// go through the entity's own methods and are picked up by change tracking
/// automatically — this interface only covers inserting newly-discovered ads
/// and looking one up by Id (needed by the save/export workflows).
/// </summary>
public interface IAdRepository
{
    Task AddAsync(Ad ad, CancellationToken cancellationToken = default);

    /// <summary>Includes the owning Advertiser -- callers building a display DTO need the page name/URL.</summary>
    Task<Ad?> GetByIdAsync(Guid adId, CancellationToken cancellationToken = default);
}
