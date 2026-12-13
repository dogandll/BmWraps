using BMWraps.Entities.Enums;

namespace BMWraps.Entities.Concrete;

/// <summary>
/// Misafir teklif kaydı. Fiyatlar snapshot olarak saklanır; katalog fiyatı değişse bile eski teklif bozulmaz.
/// </summary>
public class Quote : BaseEntity
{
    public string QuoteNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string? CustomerNotes { get; set; }

    public int VehicleTypeId { get; set; }
    public string VehicleTypeName { get; set; } = string.Empty;

    public int PpfPackageId { get; set; }
    public string PpfPackageName { get; set; } = string.Empty;
    public decimal PackagePriceSnapshot { get; set; }

    public int? WindowFilmOptionId { get; set; }
    public string? WindowFilmName { get; set; }
    public decimal? WindowFilmPriceSnapshot { get; set; }

    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
    public bool VatIncluded { get; set; } = true;
    public string Currency { get; set; } = "TRY";

    public QuoteStatus Status { get; set; } = QuoteStatus.New;
    public string? AdminNotes { get; set; }

    public DateTime? PreferredDate { get; set; }
    public string? PreferredTimeSlot { get; set; }

    public VehicleType VehicleType { get; set; } = null!;
    public PpfPackage PpfPackage { get; set; } = null!;
    public WindowFilmOption? WindowFilmOption { get; set; }
    public ICollection<QuoteItem> Items { get; set; } = new List<QuoteItem>();
    public ICollection<AppointmentRequest> AppointmentRequests { get; set; } = new List<AppointmentRequest>();
    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = new List<ScheduleSlot>();
}
