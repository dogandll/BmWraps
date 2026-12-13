using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class EmailSettingsConfiguration : IEntityTypeConfiguration<EmailSettings>
{
    public void Configure(EntityTypeBuilder<EmailSettings> builder)
    {
        builder.ToTable("EmailSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SmtpHost).HasMaxLength(200);
        builder.Property(x => x.Username).HasMaxLength(200);
        builder.Property(x => x.Password).HasMaxLength(500);
        builder.Property(x => x.FromEmail).HasMaxLength(200);
        builder.Property(x => x.FromDisplayName).HasMaxLength(150);
        builder.Property(x => x.NotifyToEmail).HasMaxLength(200);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
