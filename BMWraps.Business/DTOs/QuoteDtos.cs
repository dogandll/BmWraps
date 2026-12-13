namespace BMWraps.Business.DTOs;

public class QuoteCalculateRequestDto
{
    public int VehicleTypeId { get; set; }
    public int PpfPackageId { get; set; }
    public List<int> CoatingAreaIds { get; set; } = new();
    public int? WindowFilmOptionId { get; set; }
}

public class QuoteLineDto
{
    public int Id { get; set; }
    public string ItemType { get; set; } = string.Empty;
    public int? ReferenceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class QuoteCalculateResultDto
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? VehicleTypeName { get; set; }
    public string? PpfPackageName { get; set; }
    public string? WindowFilmName { get; set; }
    public decimal PackagePrice { get; set; }
    public decimal AreasTotal { get; set; }
    public decimal WindowFilmPrice { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
    public bool VatIncluded { get; set; } = true;
    public string Currency { get; set; } = "TRY";
    public List<QuoteLineDto> Lines { get; set; } = new();
}

public class QuoteCreateRequestDto
{
    public int VehicleTypeId { get; set; }
    public int PpfPackageId { get; set; }
    public List<int> CoatingAreaIds { get; set; } = new();
    public int? WindowFilmOptionId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? CustomerNotes { get; set; }
    public DateTime PreferredDate { get; set; }
    public string PreferredTimeSlot { get; set; } = string.Empty;
}

public class QuoteCreateResultDto
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? QuoteNumber { get; set; }
    public int? QuoteId { get; set; }
    public decimal? Total { get; set; }
}

public class QuoteListItemDto
{
    public int Id { get; set; }
    public string QuoteNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string VehicleTypeName { get; set; } = string.Empty;
    public string PpfPackageName { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? PreferredDate { get; set; }
    public string? PreferredTimeSlot { get; set; }
}

public class QuoteDetailDto : QuoteListItemDto
{
    public string? CustomerNotes { get; set; }
    public string? AdminNotes { get; set; }
    public string? WindowFilmName { get; set; }
    public decimal PackagePriceSnapshot { get; set; }
    public decimal? WindowFilmPriceSnapshot { get; set; }
    public decimal SubTotal { get; set; }
    public bool VatIncluded { get; set; }
    public List<QuoteLineDto> Items { get; set; } = new();
}
