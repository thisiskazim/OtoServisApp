using System;
using System.Collections.Generic;
using System.Text;


namespace OtoServis.Domain.Entities;

public sealed class VehicleQrTag : TenantBaseEntity
{
    public Guid QrTagId { get; private set; }
    public Guid VehicleId { get; private set; }

    private VehicleQrTag()
    {
        // EF Core için.
    }

    internal VehicleQrTag(Guid qrTagId, Vehicle vehicle)
        : base(vehicle.TenantId)
    {
        QrTagId = qrTagId;
        VehicleId = vehicle.Id;
    }
}
