using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdCollectorPro.Infrastructure.Persistence.Configurations;

public class SavedCreativeConfiguration : IEntityTypeConfiguration<SavedCreative>
{
    public void Configure(EntityTypeBuilder<SavedCreative> builder)
    {
        builder.ToTable("SavedCreatives");

        builder.HasKey(sc => sc.Id);

        // One save per ad until per-user auth exists (see SavedCreative doc
        // comment) -- also lets "save" stay a simple idempotent upsert.
        builder.HasIndex(sc => sc.AdId).IsUnique();

        builder.HasOne(sc => sc.Ad)
            .WithMany()
            .HasForeignKey(sc => sc.AdId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(sc => sc.SavedAt).IsRequired();

        builder.HasIndex(sc => sc.SavedByUserId);
        builder.HasIndex(sc => sc.SavedAt);
    }
}
