using AdCollectorPro.Application.Common.Interfaces;
using AdCollectorPro.Domain.Entities;
using AdCollectorPro.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AdCollectorPro.Infrastructure.Persistence.Repositories;

/// <inheritdoc cref="ISearchJobRepository" />
public sealed class SearchJobRepository : ISearchJobRepository
{
    private readonly ApplicationDbContext _context;

    public SearchJobRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(SearchJob searchJob, CancellationToken cancellationToken = default) =>
        await _context.SearchJobs.AddAsync(searchJob, cancellationToken);

    public Task<SearchJob?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.SearchJobs
            .AsNoTracking()
            .Include(sj => sj.Advertiser)
            .FirstOrDefaultAsync(sj => sj.Id == id, cancellationToken);

    public Task<SearchJob?> GetByIdWithAdsAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.SearchJobs
            .AsNoTracking()
            .Include(sj => sj.Ads)
            .FirstOrDefaultAsync(sj => sj.Id == id, cancellationToken);

    public Task<SearchJob?> FindRecentCompletedAsync(
        string normalizedRawInput,
        string countryCodes,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default) =>
        _context.SearchJobs
            .AsNoTracking()
            .Where(sj => sj.Status == SearchJobStatus.Completed
                && sj.CountryCodes == countryCodes
                && sj.CompletedAt != null
                && sj.CompletedAt >= sinceUtc
                && sj.RawInput.ToLower() == normalizedRawInput)
            .OrderByDescending(sj => sj.CompletedAt)
            .FirstOrDefaultAsync(cancellationToken);
}
