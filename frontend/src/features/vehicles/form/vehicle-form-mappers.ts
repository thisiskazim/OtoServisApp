import type { Vehicle, VehicleInput } from "../api/vehicle-api";

type VehicleFormValues = Omit<VehicleInput, "qrTagId" | "version">;
type SaveOptions = Pick<VehicleInput, "qrTagId" | "version">;

export function toVehicleFormValues(vehicle?: Vehicle): VehicleFormValues {
  return {
    customerId: vehicle?.customerId ?? "",
    plateNumber: vehicle?.plateNumber ?? "",
    brand: vehicle?.brand ?? "",
    model: vehicle?.model ?? "",
    vin: vehicle?.vin ?? "",
    engineNumber: vehicle?.engineNumber ?? "",
    modelYear: vehicle?.modelYear ?? null,
    fuelType: vehicle?.fuelType ?? "",
    transmissionType: vehicle?.transmissionType ?? "",
    currentKm: vehicle?.currentKm ?? null,
    notes: vehicle?.notes ?? "",
  };
}

export function toVehiclePayload(
  values: VehicleFormValues,
  { qrTagId, version }: SaveOptions,
): VehicleInput {
  return {
    ...values,
    qrTagId,
    version,
    plateNumber: values.plateNumber.replace(/\s+/g, "").toUpperCase(),
    brand: values.brand.trim(),
    model: values.model.trim(),
    vin: optionalText(values.vin)?.toUpperCase() ?? null,
    engineNumber: optionalText(values.engineNumber),
    fuelType: optionalText(values.fuelType),
    transmissionType: optionalText(values.transmissionType),
    notes: optionalText(values.notes),
  };
}

function optionalText(value: string | null): string | null {
  return value?.trim() || null;
}

export function toOptionalNumber(value: string | number | null | undefined): number | null {
  return value == null || value === "" ? null : Number(value);
}
