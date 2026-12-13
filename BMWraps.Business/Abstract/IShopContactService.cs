using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface IShopContactService
{
    Task<ShopContactDto> GetAsync(CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateAsync(ShopContactDto dto, CancellationToken cancellationToken = default);
}
