using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdCollectorPro.Infrastructure.Persistence.Repositories;

/// <inheritdoc cref="IAdvertiserRepository" />
public sealed class AdvertiserRepository : IAdvertiserRepository
{
    private readonly ApplicationDbContext _context;

    public AdvertiserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Advertiser?> GetByMetaPageIdAsync(string metaPageId, CancellationToken cancellationToken = default) =>
        _context.Advertisers
            .Include(a => a.Ads)
            .FirstOrDefaultAsync(a => a.MetaPageId == metaPageId, cancellationToken);

    public async Task AddAsync(Advertiser advertiser, CancellationToken cancellationToken = default) =>
        await _context.Advertisers.AddAsync(advertiser, cancellationToken);
}
