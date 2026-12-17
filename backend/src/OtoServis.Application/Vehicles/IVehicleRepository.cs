using OtoServis.Application.Common.Pagination;
using OtoServis.Domain.Entities;

namespace OtoServis.Application.Vehicles;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken);

    Task<Vehicle?> GetByVinAsync(
        Guid tenantId,
        string normalizedVin,
        CancellationToken cancellationToken);

    Task<VehicleWriteStatus> AddAsync(
        Vehicle vehicle,
        Guid? qrTagId,
        CancellationToken cancellationToken);

    Task<VehicleWriteStatus> SaveUpdateAsync(
        Vehicle vehicle,
        Guid? qrTagId,
        CancellationToken cancellationToken);

    Task<PagedResponse<Vehicle>> ListAsync(
        Guid tenantId, string? normalizedVin, int page, int pageSize,
        CancellationToken cancellationToken);

    Task<QrLookupResponse?> LookupQrAsync(
    Guid tenantId,
    Guid qrTagId,
    CancellationToken cancellationToken);
}
