using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Vehicles
{
    public sealed record QrLookupResponse(
      Guid QrTagId,
      Guid? LocalVehicleId,
      string? Brand,
      string? Model,
      int? ModelYear,
      string? Vin,
      bool ConflictingVins = false,
      bool IsLinkedToLocalVehicle = false);
}
