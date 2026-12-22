import { useRef } from "react";
import type { UseFormGetValues, UseFormSetValue } from "react-hook-form";
import type { QrLookup, VehicleInput } from "../api/vehicle-api";

const prefillFields = ["brand", "model", "modelYear", "vin"] as const;
type PrefillField = (typeof prefillFields)[number];

export function useVehicleQrPrefill(
  getValues: UseFormGetValues<VehicleInput>,
  setValue: UseFormSetValue<VehicleInput>,
  isEditing: boolean,
) {
  const autoFilled = useRef(new Set<PrefillField>());

  function fillFromQr(details: QrLookup) {
    for (const field of prefillFields) {
      if (isEditing && field !== "vin") continue;

      const suggested = details[field];
      const current = getValues(field);
      if (suggested == null || suggested === "" || (current != null && current !== "")) {
        continue;
      }

      autoFilled.current.add(field);
      setValue(field, suggested, { shouldDirty: true, shouldValidate: true });
    }
  }

  function clearQrPrefill() {
    for (const field of autoFilled.current) {
      setValue(field, field === "modelYear" ? null : "", { shouldDirty: true });
    }
    autoFilled.current.clear();
  }

  function keepManualValue(field: PrefillField) {
    autoFilled.current.delete(field);
  }

  return { fillFromQr, clearQrPrefill, keepManualValue };
}
