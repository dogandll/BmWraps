using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class VehicleTypeAreaPriceConfiguration : IEntityTypeConfiguration<VehicleTypeAreaPrice>
{
    public void Configure(EntityTypeBuilder<VehicleTypeAreaPrice> builder)
    {
        builder.ToTable("VehicleTypeAreaPrices");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Price).HasPrecision(18, 2);

        builder.HasOne(x => x.VehicleType)
            .WithMany(x => x.AreaPrices)
            .HasForeignKey(x => x.VehicleTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CoatingArea)
            .WithMany(x => x.AreaPrices)
            .HasForeignKey(x => x.CoatingAreaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.VehicleTypeId, x.CoatingAreaId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
