using BMWraps.Business.DTOs;

namespace BMWraps.Business.Abstract;

public interface ICatalogService
{
    Task<QuoteWizardCatalogDto> GetWizardCatalogAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CoatingAreaDto>> GetAreasWithPricesAsync(int vehicleTypeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PpfPackageDto>> GetPackagesAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CoatingAreaDto>> GetCoatingAreasAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WindowFilmOptionDto>> GetWindowFilmsAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AreaPriceDto>> GetAreaPricesAsync(CancellationToken cancellationToken = default);
    Task UpdateAreaPriceAsync(int id, decimal price, CancellationToken cancellationToken = default);
    Task UpdatePackagePriceAsync(int id, decimal basePrice, CancellationToken cancellationToken = default);
    Task UpdateWindowFilmPriceAsync(int id, decimal price, CancellationToken cancellationToken = default);

    Task<(bool Success, string? Error)> CreatePackageAsync(PpfPackageDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdatePackageAsync(PpfPackageDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> DeletePackageAsync(int id, CancellationToken cancellationToken = default);

    Task<(bool Success, string? Error)> CreateWindowFilmAsync(WindowFilmOptionDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> UpdateWindowFilmAsync(WindowFilmOptionDto dto, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> DeleteWindowFilmAsync(int id, CancellationToken cancellationToken = default);
}
