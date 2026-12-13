namespace BMWraps.Business.DTOs;

public class VehicleTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconCssClass { get; set; }
    public string? ImagePath { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class PpfPackageDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public string? WarrantyText { get; set; }
    public decimal BasePrice { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class CoatingAreaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? IconCssClass { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public decimal? PriceForSelectedVehicle { get; set; }
}

public class WindowFilmOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class QuoteWizardCatalogDto
{
    public List<VehicleTypeDto> VehicleTypes { get; set; } = new();
    public List<PpfPackageDto> Packages { get; set; } = new();
    public List<CoatingAreaDto> CoatingAreas { get; set; } = new();
    public List<WindowFilmOptionDto> WindowFilms { get; set; } = new();
}

public class AreaPriceDto
{
    public int Id { get; set; }
    public int VehicleTypeId { get; set; }
    public string VehicleTypeName { get; set; } = string.Empty;
    public int CoatingAreaId { get; set; }
    public string CoatingAreaName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}
