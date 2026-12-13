using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class PpfPackageConfiguration : IEntityTypeConfiguration<PpfPackage>
{
    public void Configure(EntityTypeBuilder<PpfPackage> builder)
    {
        builder.ToTable("PpfPackages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Brand).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.WarrantyText).HasMaxLength(200);
        builder.Property(x => x.BasePrice).HasPrecision(18, 2);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
