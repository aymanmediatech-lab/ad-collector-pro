using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdCollectorPro.Infrastructure.Persistence.Configurations;

public class AdConfiguration : IEntityTypeConfiguration<Ad>
{
    public void Configure(EntityTypeBuilder<Ad> builder)
    {
        builder.ToTable("Ads");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.MetaAdArchiveId)
            .HasMaxLength(64)
            .IsRequired();

        // Same physical ad re-collected on a later job must update the
        // existing row, not create a duplicate.
        builder.HasIndex(a => a.MetaAdArchiveId)
            .IsUnique();

        builder.Property(a => a.AdLibraryUrl)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(a => a.CreativeType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        // Flags enum stored as its underlying int — cheaper to index/filter
        // on than a string, and the value is only ever read back through
        // code that knows the enum, never queried ad hoc in raw SQL.
        builder.Property(a => a.Platforms)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.PrimaryText).HasMaxLength(4000);
        builder.Property(a => a.Headline).HasMaxLength(512);
        builder.Property(a => a.Description).HasMaxLength(2000);
        builder.Property(a => a.CallToAction).HasMaxLength(64);
        builder.Property(a => a.MediaUrl).HasMaxLength(2048);
        builder.Property(a => a.ThumbnailUrl).HasMaxLength(2048);
        builder.Property(a => a.LandingPageUrl).HasMaxLength(2048);
        builder.Property(a => a.Country).HasMaxLength(8);

        builder.Property(a => a.StartDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(a => a.EndDate)
            .HasColumnType("date");

        builder.Property(a => a.ActiveVariationCount)
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(a => a.WinningScore)
            .HasColumnType("decimal(5,2)");

        builder.Property(a => a.CreatedAt).IsRequired();
        builder.Property(a => a.UpdatedAt).IsRequired();

        // RunningDays is derived at read time from StartDate/EndDate — not
        // persisted, so it can never drift out of sync with those columns.
        builder.Ignore(a => a.RunningDays);
        builder.Ignore(a => a.IsActive);

        // Ad -> Advertiser relationship (FK, delete behavior) is configured
        // once, from AdvertiserConfiguration, to avoid two configs fighting
        // over the same navigation.

        builder.HasOne(a => a.SearchJob)
            .WithMany(sj => sj.Ads)
            .HasForeignKey(a => a.SearchJobId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Navigation(a => a.SearchJob)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Hot query paths: "winning creatives for advertiser X, running
        // duration >= 60 days" and "ads collected in job Y ordered by score".
        builder.HasIndex(a => new { a.AdvertiserId, a.StartDate });
        builder.HasIndex(a => new { a.AdvertiserId, a.WinningScore });
        builder.HasIndex(a => a.SearchJobId);
        builder.HasIndex(a => a.Status);
    }
}
