using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class CorporatePageConfiguration : IEntityTypeConfiguration<CorporatePage>
{
    public void Configure(EntityTypeBuilder<CorporatePage> builder)
    {
        builder.ToTable("CorporatePages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Subtitle).HasMaxLength(200);
        builder.Property(x => x.Heading).HasMaxLength(300);
        builder.HasIndex(x => x.Key).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.HasMany(x => x.Sections)
            .WithOne(x => x.Page)
            .HasForeignKey(x => x.CorporatePageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
