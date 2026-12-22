using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Vehicles
{
    public sealed class VehicleRequest
    {
        public required Guid CustomerId { get; init; }
        public Guid? QrTagId { get; init; }
        public Guid? Version { get; init; }
        public required string PlateNumber { get; init; }
        public required string Brand { get; init; }
        public required string Model { get; init; }

        public string? Vin { get; init; }

        public string? EngineNumber { get; init; }
        public int? ModelYear { get; init; }
        public string? FuelType { get; init; }
        public string? TransmissionType { get; init; }
        public int? CurrentKm { get; init; }
        public string? Notes { get; init; }
    }
}
