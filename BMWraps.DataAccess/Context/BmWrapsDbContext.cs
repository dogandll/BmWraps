using BMWraps.Entities.Concrete;
using BMWraps.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.DataAccess.Context;

public class BmWrapsDbContext : IdentityDbContext<AppUser>
{
    public BmWrapsDbContext(DbContextOptions<BmWrapsDbContext> options) : base(options)
    {
    }

    public DbSet<VehicleType> VehicleTypes => Set<VehicleType>();
    public DbSet<PpfPackage> PpfPackages => Set<PpfPackage>();
    public DbSet<CoatingArea> CoatingAreas => Set<CoatingArea>();
    public DbSet<VehicleTypeAreaPrice> VehicleTypeAreaPrices => Set<VehicleTypeAreaPrice>();
    public DbSet<WindowFilmOption> WindowFilmOptions => Set<WindowFilmOption>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<QuoteItem> QuoteItems => Set<QuoteItem>();
    public DbSet<AppointmentRequest> AppointmentRequests => Set<AppointmentRequest>();
    public DbSet<ScheduleSlot> ScheduleSlots => Set<ScheduleSlot>();
    public DbSet<WorkingHoursSettings> WorkingHoursSettings => Set<WorkingHoursSettings>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<FaqItem> FaqItems => Set<FaqItem>();
    public DbSet<ShopContactSettings> ShopContactSettings => Set<ShopContactSettings>();
    public DbSet<WhatsAppSettings> WhatsAppSettings => Set<WhatsAppSettings>();
    public DbSet<EmailSettings> EmailSettings => Set<EmailSettings>();
    public DbSet<CorporatePage> CorporatePages => Set<CorporatePage>();
    public DbSet<CorporateSection> CorporateSections => Set<CorporateSection>();
    public DbSet<BrandLogo> BrandLogos => Set<BrandLogo>();
    public DbSet<ExtraService> ExtraServices => Set<ExtraService>();
    public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BmWrapsDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAuditFields();
        return base.SaveChanges();
    }

    private void ApplyAuditFields()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.IsDeleted = false;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
            else if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.UpdatedAt = utcNow;
            }
        }
    }
}
