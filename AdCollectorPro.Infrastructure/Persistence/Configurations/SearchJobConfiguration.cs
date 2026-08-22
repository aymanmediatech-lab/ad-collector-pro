using AdCollectorPro.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdCollectorPro.Infrastructure.Persistence.Configurations;

public class SearchJobConfiguration : IEntityTypeConfiguration<SearchJob>
{
    public void Configure(EntityTypeBuilder<SearchJob> builder)
    {
        builder.ToTable("SearchJobs");

        builder.HasKey(sj => sj.Id);

        builder.Property(sj => sj.RawInput)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(sj => sj.InputType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(sj => sj.CountryCodes)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(sj => sj.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(sj => sj.ErrorMessage)
            .HasMaxLength(2000);

        builder.Property(sj => sj.TotalAdsFound)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(sj => sj.CreatedAt).IsRequired();

        builder.HasOne(sj => sj.Advertiser)
            .WithMany()
            .HasForeignKey(sj => sj.AdvertiserId)
            .OnDelete(DeleteBehavior.SetNull);

        // The Ad <-> SearchJob relationship itself (FK, delete behavior) is
        // configured once, from AdConfiguration, to avoid two configs
        // fighting over the same navigation.
        builder.Navigation(sj => sj.Ads)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Dashboard/status polling queries: "my recent jobs", "jobs still running".
        builder.HasIndex(sj => sj.RequestedByUserId);
        builder.HasIndex(sj => sj.Status);
        builder.HasIndex(sj => sj.CreatedAt);
    }
}
