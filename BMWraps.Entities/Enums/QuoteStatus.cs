namespace BMWraps.Entities.Enums;

public enum QuoteStatus : byte
{
    New = 0,
    Reviewed = 1,
    Contacted = 2,
    Approved = 3,
    Rejected = 4,
    ConvertedToAppointment = 5,
    Cancelled = 6
}
