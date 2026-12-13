using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class BrandLogoConfiguration : IEntityTypeConfiguration<BrandLogo>
{
    public void Configure(EntityTypeBuilder<BrandLogo> builder)
    {
        builder.ToTable("BrandLogos");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ImagePath).HasMaxLength(400).IsRequired();
        builder.Property(x => x.AltText).HasMaxLength(200);
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
