using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class ShopContactSettingsConfiguration : IEntityTypeConfiguration<ShopContactSettings>
{
    public void Configure(EntityTypeBuilder<ShopContactSettings> builder)
    {
        builder.ToTable("ShopContactSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ShopName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Address).HasMaxLength(500).IsRequired();
        builder.Property(x => x.WorkingHoursText).HasMaxLength(200);
        builder.Property(x => x.GoogleMapsEmbedUrl).HasMaxLength(2000);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
