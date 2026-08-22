using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdCollectorPro.Infrastructure.Persistence.Repositories;

/// <inheritdoc cref="IAdRepository" />
public sealed class AdRepository : IAdRepository
{
    private readonly ApplicationDbContext _context;

    public AdRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Ad ad, CancellationToken cancellationToken = default) =>
        await _context.Ads.AddAsync(ad, cancellationToken);

    public Task<Ad?> GetByIdAsync(Guid adId, CancellationToken cancellationToken = default) =>
        _context.Ads
            .AsNoTracking()
            .Include(a => a.Advertiser)
            .FirstOrDefaultAsync(a => a.Id == adId, cancellationToken);
}
