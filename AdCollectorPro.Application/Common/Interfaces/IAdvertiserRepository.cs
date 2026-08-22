using AdCollectorPro.Domain.Entities;

namespace AdCollectorPro.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction for the <see cref="Advertiser"/> aggregate root
/// (project §7 — infrastructure/persistence concerns stay behind an
/// interface so the Application layer never depends on EF Core directly).
/// </summary>
public interface IAdvertiserRepository
{
    /// <summary>
    /// Looks up a previously-collected advertiser by Meta's canonical Page
    /// ID, including its currently known ads (needed by the search
    /// orchestrator to dedupe re-collected ads by MetaAdArchiveId). Returns
    /// null when this page has never been collected before.
    /// </summary>
    Task<Advertiser?> GetByMetaPageIdAsync(string metaPageId, CancellationToken cancellationToken = default);

    Task AddAsync(Advertiser advertiser, CancellationToken cancellationToken = default);
}
