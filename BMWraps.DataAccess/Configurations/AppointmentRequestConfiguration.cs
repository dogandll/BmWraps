using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class AppointmentRequestConfiguration : IEntityTypeConfiguration<AppointmentRequest>
{
    public void Configure(EntityTypeBuilder<AppointmentRequest> builder)
    {
        builder.ToTable("AppointmentRequests");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.CustomerEmail).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CustomerPhone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.PreferredTimeSlot).HasMaxLength(50);
        builder.Property(x => x.Message).HasMaxLength(2000);
        builder.Property(x => x.AdminNotes).HasMaxLength(2000);

        builder.HasOne(x => x.Quote)
            .WithMany(x => x.AppointmentRequests)
            .HasForeignKey(x => x.QuoteId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
