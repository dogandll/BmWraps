using BMWraps.Entities.Enums;

namespace BMWraps.Entities.Concrete;

/// <summary>Teklif kalemi — birim fiyat anlık görüntü (snapshot).</summary>
public class QuoteItem : BaseEntity
{
    public int QuoteId { get; set; }
    public QuoteItemType ItemType { get; set; }
    public int? ReferenceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal LineTotal { get; set; }
    public int DisplayOrder { get; set; }

    public Quote Quote { get; set; } = null!;
}
