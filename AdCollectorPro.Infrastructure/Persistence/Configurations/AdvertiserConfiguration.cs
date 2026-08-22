using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdCollectorPro.Infrastructure.Persistence.Configurations;

public class AdvertiserConfiguration : IEntityTypeConfiguration<Advertiser>
{
    public void Configure(EntityTypeBuilder<Advertiser> builder)
    {
        builder.ToTable("Advertisers");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.MetaPageId)
            .HasMaxLength(64)
            .IsRequired();

        // One row per Meta page — re-searching the same page updates the
        // existing Advertiser instead of creating duplicates.
        builder.HasIndex(a => a.MetaPageId)
            .IsUnique();

        builder.Property(a => a.PageName)
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(a => a.PageName);

        builder.Property(a => a.PageUrl)
            .HasMaxLength(1024);

        builder.Property(a => a.InstagramHandle)
            .HasMaxLength(128);

        builder.Property(a => a.Country)
            .HasMaxLength(8);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .IsRequired();

        builder.HasMany(a => a.Ads)
            .WithOne(ad => ad.Advertiser)
            .HasForeignKey(ad => ad.AdvertiserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Backing field access for the private List<Ad> collection
        // (Ads is exposed only as IReadOnlyCollection<Ad> with no setter).
        builder.Navigation(a => a.Ads)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
