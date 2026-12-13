using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class WindowFilmOptionConfiguration : IEntityTypeConfiguration<WindowFilmOption>
{
    public void Configure(EntityTypeBuilder<WindowFilmOption> builder)
    {
        builder.ToTable("WindowFilmOptions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Brand).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
