namespace AdCollectorPro.Application.Common.Interfaces;

/// <summary>
/// Commits changes made through the repository interfaces in a single
/// transaction. Kept deliberately minimal (project §17 — no unnecessary
/// abstraction) rather than a full generic-repository/unit-of-work framework.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
