using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Domain.Entities
{
    public sealed class QrTag : BaseEntity
    {
        public VehicleQrTag BindTo(Vehicle vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            if (!IsActive)
            {
                throw new InvalidOperationException(
                    "Pasif QR etiketi araca bağlanamaz.");
            }

            return new VehicleQrTag(Id, vehicle);
        }
    }
}
