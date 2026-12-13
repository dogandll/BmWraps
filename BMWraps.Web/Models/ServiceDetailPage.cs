using BMWraps.Business.DTOs;

namespace BMWraps.Web.Models;

public class ServiceDetailPage
{
    public ExtraServiceDto Service { get; set; } = new();
    public IReadOnlyList<ExtraServiceDto> Others { get; set; } = Array.Empty<ExtraServiceDto>();
}
