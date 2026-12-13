using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class GalleryItemConfiguration : IEntityTypeConfiguration<GalleryItem>
{
    public void Configure(EntityTypeBuilder<GalleryItem> builder)
    {
        builder.ToTable("GalleryItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ImagePath).HasMaxLength(400).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.AltText).HasMaxLength(200);
        builder.Property(x => x.LinkUrl).HasMaxLength(500);
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
