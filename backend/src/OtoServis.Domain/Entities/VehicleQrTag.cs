using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public sealed class VehicleQrTag
    {
        public Guid QrTagId { get; private set; }
        public Guid TenantId { get; private set; }
        public Guid VehicleId { get; private set; }

        private VehicleQrTag()
        {
            // EF Core için.
        }

        internal VehicleQrTag(Guid qrTagId, Vehicle vehicle)
        {
            QrTagId = qrTagId;
            TenantId = vehicle.TenantId;
            VehicleId = vehicle.Id;
        }
    }
}
