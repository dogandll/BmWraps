using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class CorporateSectionConfiguration : IEntityTypeConfiguration<CorporateSection>
{
    public void Configure(EntityTypeBuilder<CorporateSection> builder)
    {
        builder.ToTable("CorporateSections");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Heading).HasMaxLength(300);
        builder.Property(x => x.Body).IsRequired();
        builder.HasIndex(x => new { x.CorporatePageId, x.DisplayOrder });
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
