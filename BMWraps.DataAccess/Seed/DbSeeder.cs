using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BMWraps.DataAccess.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BmWrapsDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.MigrateAsync();

        if (await db.VehicleTypes.AnyAsync())
        {
            logger.LogInformation("Katalog seed verisi zaten mevcut.");
            return;
        }

        logger.LogInformation("Başlangıç katalog verisi yükleniyor...");

        var vehicleTypes = new List<VehicleType>
        {
            new() { Name = "Sedan", DisplayOrder = 1, IconCssClass = "icon-sedan" },
            new() { Name = "SUV", DisplayOrder = 2, IconCssClass = "icon-suv" },
            new() { Name = "Hatchback", DisplayOrder = 3, IconCssClass = "icon-hatchback" },
            new() { Name = "Coupe", DisplayOrder = 4, IconCssClass = "icon-coupe" },
            new() { Name = "Cabrio", DisplayOrder = 5, IconCssClass = "icon-cabrio" },
            new() { Name = "Ticari", DisplayOrder = 6, IconCssClass = "icon-commercial" },
            new() { Name = "Karavan", DisplayOrder = 7, IconCssClass = "icon-caravan" },
            new() { Name = "Pickup", DisplayOrder = 8, IconCssClass = "icon-pickup" }
        };

        var packages = new List<PpfPackage>
        {
            new()
            {
                Name = "XPEL Premium Seri",
                Brand = "XPEL",
                WarrantyText = "10 Yıl Garanti",
                BasePrice = 12500m,
                DisplayOrder = 1,
                Description = "Premium boya koruma filmi"
            },
            new()
            {
                Name = "3M Scotchgard Pro",
                Brand = "3M",
                WarrantyText = "7 Yıl Garanti",
                BasePrice = 9800m,
                DisplayOrder = 2
            },
            new()
            {
                Name = "LLumar Platinum",
                Brand = "LLumar",
                WarrantyText = "8 Yıl Garanti",
                BasePrice = 11000m,
                DisplayOrder = 3
            }
        };

        var areas = new List<CoatingArea>
        {
            new() { Name = "Kaput", Code = "HOOD", DisplayOrder = 1 },
            new() { Name = "Ön Tampon", Code = "FRONT_BUMPER", DisplayOrder = 2 },
            new() { Name = "Arka Tampon", Code = "REAR_BUMPER", DisplayOrder = 3 },
            new() { Name = "Aynalar", Code = "MIRRORS", DisplayOrder = 4 },
            new() { Name = "Çamurluklar", Code = "FENDERS", DisplayOrder = 5 },
            new() { Name = "Kapı Kolları", Code = "DOOR_HANDLES", DisplayOrder = 6 },
            new() { Name = "Marşpiyel", Code = "SIDE_SKIRTS", DisplayOrder = 7 },
            new() { Name = "Tavan", Code = "ROOF", DisplayOrder = 8 },
            new() { Name = "Bagaj", Code = "TRUNK", DisplayOrder = 9 }
        };

        var windowFilms = new List<WindowFilmOption>
        {
            new() { Name = "Llumar %35 - Komple Cam", Brand = "Llumar", Price = 5000m, DisplayOrder = 1 },
            new() { Name = "Llumar %20 - Yan + Arka", Brand = "Llumar", Price = 3800m, DisplayOrder = 2 },
            new() { Name = "Cam Filmi İstemiyorum", Brand = null, Price = 0m, DisplayOrder = 99, Description = "Opsiyonel adımı atlamak için" }
        };

        db.VehicleTypes.AddRange(vehicleTypes);
        db.PpfPackages.AddRange(packages);
        db.CoatingAreas.AddRange(areas);
        db.WindowFilmOptions.AddRange(windowFilms);
        await db.SaveChangesAsync();

        var baseAreaPrices = new Dictionary<string, decimal>
        {
            ["HOOD"] = 4500m,
            ["FRONT_BUMPER"] = 3500m,
            ["REAR_BUMPER"] = 3200m,
            ["MIRRORS"] = 1500m,
            ["FENDERS"] = 2800m,
            ["DOOR_HANDLES"] = 900m,
            ["SIDE_SKIRTS"] = 2000m,
            ["ROOF"] = 5500m,
            ["TRUNK"] = 3000m
        };

        var typeMultipliers = new Dictionary<string, decimal>
        {
            ["Sedan"] = 1.00m,
            ["SUV"] = 1.20m,
            ["Hatchback"] = 0.95m,
            ["Coupe"] = 1.05m,
            ["Cabrio"] = 1.10m,
            ["Ticari"] = 1.25m,
            ["Karavan"] = 1.40m,
            ["Pickup"] = 1.30m
        };

        var priceRows = new List<VehicleTypeAreaPrice>();
        foreach (var vt in vehicleTypes)
        {
            var multiplier = typeMultipliers[vt.Name];
            foreach (var area in areas)
            {
                priceRows.Add(new VehicleTypeAreaPrice
                {
                    VehicleTypeId = vt.Id,
                    CoatingAreaId = area.Id,
                    Price = Math.Round(baseAreaPrices[area.Code!] * multiplier, 0, MidpointRounding.AwayFromZero),
                    IsActive = true
                });
            }
        }

        db.VehicleTypeAreaPrices.AddRange(priceRows);
        await db.SaveChangesAsync();

        logger.LogInformation(
            "Katalog seed tamamlandı: {VehicleCount} araç tipi, {AreaCount} kaplama alanı, {PriceCount} fiyat.",
            vehicleTypes.Count, areas.Count, priceRows.Count);
    }
}
