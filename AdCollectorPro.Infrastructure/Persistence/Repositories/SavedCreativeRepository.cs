using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdCollectorPro.Infrastructure.Persistence.Repositories;

/// <inheritdoc cref="ISavedCreativeRepository" />
public sealed class SavedCreativeRepository : ISavedCreativeRepository
{
    private readonly ApplicationDbContext _context;

    public SavedCreativeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<SavedCreative?> GetByAdIdAsync(Guid adId, CancellationToken cancellationToken = default) =>
        _context.SavedCreatives.FirstOrDefaultAsync(sc => sc.AdId == adId, cancellationToken);

    public async Task AddAsync(SavedCreative savedCreative, CancellationToken cancellationToken = default) =>
        await _context.SavedCreatives.AddAsync(savedCreative, cancellationToken);

    public void Remove(SavedCreative savedCreative) =>
        _context.SavedCreatives.Remove(savedCreative);

    public async Task<HashSet<Guid>> GetSavedAdIdsAsync(IReadOnlyCollection<Guid> adIds, CancellationToken cancellationToken = default)
    {
        if (adIds.Count == 0)
            return [];

        var saved = await _context.SavedCreatives
            .AsNoTracking()
            .Where(sc => adIds.Contains(sc.AdId))
            .Select(sc => sc.AdId)
            .ToListAsync(cancellationToken);

        return [.. saved];
    }

    public async Task<IReadOnlyList<SavedCreative>> GetAllWithAdsAsync(CancellationToken cancellationToken = default) =>
        await _context.SavedCreatives
            .AsNoTracking()
            .Include(sc => sc.Ad)
            .ThenInclude(ad => ad.Advertiser)
            .OrderByDescending(sc => sc.SavedAt)
            .ToListAsync(cancellationToken);
}
