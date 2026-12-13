using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        builder.ToTable("Quotes");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.QuoteNumber).HasMaxLength(30).IsRequired();
        builder.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.CustomerEmail).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CustomerPhone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.CustomerNotes).HasMaxLength(2000);
        builder.Property(x => x.VehicleTypeName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.PpfPackageName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.WindowFilmName).HasMaxLength(150);
        builder.Property(x => x.AdminNotes).HasMaxLength(2000);
        builder.Property(x => x.PreferredTimeSlot).HasMaxLength(30);
        builder.Property(x => x.PreferredDate).HasColumnType("date");
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();

        builder.Property(x => x.PackagePriceSnapshot).HasPrecision(18, 2);
        builder.Property(x => x.WindowFilmPriceSnapshot).HasPrecision(18, 2);
        builder.Property(x => x.SubTotal).HasPrecision(18, 2);
        builder.Property(x => x.Total).HasPrecision(18, 2);

        builder.HasIndex(x => x.QuoteNumber).IsUnique();
        builder.HasIndex(x => x.CustomerEmail);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAt);

        builder.HasOne(x => x.VehicleType)
            .WithMany(x => x.Quotes)
            .HasForeignKey(x => x.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PpfPackage)
            .WithMany(x => x.Quotes)
            .HasForeignKey(x => x.PpfPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.WindowFilmOption)
            .WithMany(x => x.Quotes)
            .HasForeignKey(x => x.WindowFilmOptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
