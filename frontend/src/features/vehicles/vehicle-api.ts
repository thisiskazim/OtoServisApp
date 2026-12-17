import { apiClient } from "@/lib/api/client";
import type { PagedResponse } from "@/lib/api/pagination";

export type VehicleInput = {
  customerId: string;
  plateNumber: string;
  brand: string;
  model: string;
  vin: string | null;
  engineNumber: string | null;
  modelYear: number | null;
  fuelType: string | null;
  transmissionType: string | null;
  currentKm: number | null;
  notes: string | null;
};

export type Vehicle = VehicleInput & { id: string };
export const vinPattern = /^[A-HJ-NPR-Z0-9]{17}$/i;

export async function listVehicles(page: number, pageSize: number, vin: string, signal?: AbortSignal) {
  const { data } = await apiClient.get<PagedResponse<Vehicle>>("/vehicles", {
    params: { page, pageSize, vin: vin || undefined }, signal,
  });
  return data;
}

export async function getVehicle(id: string, signal: AbortSignal) {
  const { data } = await apiClient.get<Vehicle>(`/vehicles/${id}`, { signal });
  return data;
}

export async function saveVehicle(input: VehicleInput, id?: string) {
  const response = id
    ? await apiClient.put<Vehicle>(`/vehicles/${id}`, input)
    : await apiClient.post<Vehicle>("/vehicles", input);
  return response.data;
}
