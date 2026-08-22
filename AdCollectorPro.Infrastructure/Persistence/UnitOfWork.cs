using AdCollectorPro.Application.Common.Interfaces;

namespace AdCollectorPro.Infrastructure.Persistence;

/// <inheritdoc cref="IUnitOfWork" />
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
