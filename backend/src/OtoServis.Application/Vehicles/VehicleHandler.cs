using OtoServis.Application.Auth;
using OtoServis.Application.Common.Pagination;
using OtoServis.Application.Customers;
using OtoServis.Domain.Entities;

namespace OtoServis.Application.Vehicles;

public sealed class VehicleHandler(
    IVehicleRepository vehicleRepository,
    ICustomerRepository customerRepository,
    ICurrentTenant currentTenant)
{
    public async Task<VehicleWriteResult> CreateAsync(
        VehicleRequest request,
        CancellationToken cancellationToken)
    {
        var tenantId = GetTenantId();

        var customer = await customerRepository.GetByIdAsync(
            request.CustomerId, cancellationToken);

        if (customer is null)
            return new(VehicleWriteStatus.CustomerNotFound);

        var vehicle = new Vehicle(
         tenantId: tenantId,
         customerId: customer.Id,
         plateNumber: request.PlateNumber,
         brand: request.Brand,
         model: request.Model,
         engineNumber: request.EngineNumber,
         modelYear: request.ModelYear,
         fuelType: request.FuelType,
         transmissionType: request.TransmissionType,
         currentKm: request.CurrentKm,
         notes: request.Notes,
            vin: request.Vin);

  
        var status = await vehicleRepository.AddAsync(
            vehicle, request.QrTagId, cancellationToken);
        return ToResult(status, vehicle);
    }

    public async Task<VehicleResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(
            GetTenantId(), id, cancellationToken);

        return vehicle is null ? null : VehicleResponse.From(vehicle);
    }

    public async Task<VehicleResponse?> GetByVinAsync(
        string vin,
        CancellationToken cancellationToken)
    {
        var normalizedVin = Vehicle.NormalizeVin(vin);

        var vehicle = await vehicleRepository.GetByVinAsync(
            GetTenantId(), normalizedVin, cancellationToken);

        return vehicle is null ? null : VehicleResponse.From(vehicle);
    }

    public async Task<VehicleWriteResult> UpdateAsync(
        Guid id,
        VehicleRequest request,
        CancellationToken cancellationToken)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(
            GetTenantId(), id, cancellationToken);

        if (vehicle is null)
            return new(VehicleWriteStatus.VehicleNotFound);

        if (vehicle.CustomerId != request.CustomerId)
        {
            var customer = await customerRepository.GetByIdAsync(
                request.CustomerId, cancellationToken);

            if (customer is null)
                return new(VehicleWriteStatus.CustomerNotFound);
        }
        vehicle.UpdateInformation(
            customerId: request.CustomerId,
            plateNumber: request.PlateNumber,
            brand: request.Brand,
            model: request.Model,
            engineNumber: request.EngineNumber,
            modelYear: request.ModelYear,
            fuelType: request.FuelType,
            transmissionType: request.TransmissionType,
            currentKm: request.CurrentKm,
            notes: request.Notes,
            vin: request.Vin);

    
        var status = await vehicleRepository.SaveUpdateAsync(
            vehicle, request.QrTagId, cancellationToken);
        return ToResult(status, vehicle);
    }

    public async Task<PagedResponse<VehicleResponse>> ListAsync(
        string? normalizedVin, int page, int pageSize, CancellationToken cancellationToken)
    {
        var result = await vehicleRepository.ListAsync(GetTenantId(), normalizedVin, page, pageSize, cancellationToken);
        return new(result.Items.Select(VehicleResponse.From).ToArray(), result.Page, result.PageSize, result.TotalCount);
    }

    public Task<QrLookupResponse?> LookupQrAsync(
    Guid qrTagId,
    CancellationToken cancellationToken)
    {
        return vehicleRepository.LookupQrAsync(
            GetTenantId(),
            qrTagId,
            cancellationToken);
    }

    private Guid GetTenantId() =>
        currentTenant.TenantId
        ?? throw new InvalidOperationException("Araç işlemi için servis kimliği gereklidir.");

    private static VehicleWriteResult ToResult(VehicleWriteStatus status, Vehicle vehicle) =>
        status == VehicleWriteStatus.Saved
            ? new(status, VehicleResponse.From(vehicle))
            : new(status);
}
