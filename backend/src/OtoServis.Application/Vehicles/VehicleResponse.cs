using OtoServis.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Vehicles
{
    public sealed record VehicleResponse(
    Guid Id,
    Guid Version,
    Guid CustomerId,
    string PlateNumber,
    string Brand,
    string Model,
    string? Vin,
    string? EngineNumber,
    int? ModelYear,
    string? FuelType,
    string? TransmissionType,
    int? CurrentKm,
    string? Notes)
    {
        internal static VehicleResponse From(Vehicle vehicle) => new(
            vehicle.Id,
            vehicle.Version,
            vehicle.CustomerId,
            vehicle.PlateNumber,
            vehicle.Brand,
            vehicle.Model,
            vehicle.Vin,
            vehicle.EngineNumber,
            vehicle.ModelYear,
            vehicle.FuelType,
            vehicle.TransmissionType,
            vehicle.CurrentKm,
            vehicle.Notes);
    }
}
