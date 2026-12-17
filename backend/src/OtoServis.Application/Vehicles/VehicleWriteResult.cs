using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Vehicles;

public enum VehicleWriteStatus
{
    Saved,
    VehicleNotFound,
    CustomerNotFound,
    PlateAlreadyInUse,
    VinAlreadyInUse,
    ConcurrentChange,
    QrUnavailable,
    QrConflict,
}

public sealed record VehicleWriteResult(
    VehicleWriteStatus Status,
    VehicleResponse? Vehicle = null);
