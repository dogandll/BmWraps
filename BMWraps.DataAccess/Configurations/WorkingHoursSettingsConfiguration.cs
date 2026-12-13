using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BMWraps.DataAccess.Configurations;

public class WorkingHoursSettingsConfiguration : IEntityTypeConfiguration<WorkingHoursSettings>
{
    public void Configure(EntityTypeBuilder<WorkingHoursSettings> builder)
    {
        builder.ToTable("WorkingHoursSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.WorkingDaysCsv).HasMaxLength(50).IsRequired();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
