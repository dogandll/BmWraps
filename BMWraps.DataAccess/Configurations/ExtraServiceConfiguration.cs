using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class ExtraServiceConfiguration : IEntityTypeConfiguration<ExtraService>
{
    public void Configure(EntityTypeBuilder<ExtraService> builder)
    {
        builder.ToTable("ExtraServices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(160).IsRequired();
        builder.Property(x => x.BadgeLabel).HasMaxLength(20);
        builder.Property(x => x.ImagePath).HasMaxLength(400).IsRequired();
        builder.Property(x => x.HeroImagePath).HasMaxLength(400);
        builder.Property(x => x.Summary).HasMaxLength(600).IsRequired();
        builder.Property(x => x.DetailText).HasMaxLength(8000).IsRequired();
        builder.Property(x => x.IncludedItems).HasMaxLength(2000);
        builder.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
