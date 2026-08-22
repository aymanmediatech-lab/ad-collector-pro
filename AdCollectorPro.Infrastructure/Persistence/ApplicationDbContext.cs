using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdCollectorPro.Infrastructure.Persistence;

/// <summary>
/// EF Core context for SQL Server. Kept thin on purpose — schema detail
/// lives in the IEntityTypeConfiguration classes under ./Configurations,
/// applied automatically via ApplyConfigurationsFromAssembly so adding a
/// new entity config doesn't require touching this file.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Advertiser> Advertisers => Set<Advertiser>();
    public DbSet<Ad> Ads => Set<Ad>();
    public DbSet<SearchJob> SearchJobs => Set<SearchJob>();
    public DbSet<SavedCreative> SavedCreatives => Set<SavedCreative>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
