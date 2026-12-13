using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class WhatsAppSettingsConfiguration : IEntityTypeConfiguration<WhatsAppSettings>
{
    public void Configure(EntityTypeBuilder<WhatsAppSettings> builder)
    {
        builder.ToTable("WhatsAppSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Phone).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ButtonText).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Position).HasMaxLength(8).IsRequired();
        builder.Property(x => x.PrefillMessage).HasMaxLength(300);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
