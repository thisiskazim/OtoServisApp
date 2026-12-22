import { vinPattern } from "../api/vehicle-api";

const MAX_PLATE_LENGTH = 13;
export const MAX_CURRENT_KM = 2_147_483_647;

export function validatePlateNumber(value: string): true | string {
  const plate = value.replace(/\s+/g, "");

  if (!plate) return "Plakayı girin.";

  if (plate.length > MAX_PLATE_LENGTH) {
    return `Plaka boşluklar hariç en fazla ${MAX_PLATE_LENGTH} karakter olabilir.`;
  }

  return true;
}

export function validateVin(value: string | null): true | string {
  const vin = value?.trim();

  if (!vin) return true;

  return vinPattern.test(vin) || "17 karakter girin. I, O ve Q kullanılamaz.";
}

export function validateBrand(value: string): true | string {
  return Boolean(value.trim()) || "Markayı girin.";
}

export function validateModel(value: string): true | string {
  return Boolean(value.trim()) || "Modeli girin.";
}

export function validateModelYear(value: number | null): true | string {
  if (value == null) return true;

  return (Number.isInteger(value) && value >= 1950 && value <= new Date().getFullYear() + 1 )
    || "Dört haneli model yılı girin.";
}

export function validateCurrentKm(value: number | null): true | string {
  if (value == null) return true;

  return (Number.isInteger(value) && value >= 0 && value <= MAX_CURRENT_KM)
    || "Geçerli bir kilometre girin.";
}
