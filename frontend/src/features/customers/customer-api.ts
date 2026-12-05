import { apiClient } from "@/lib/api/client";

export type CustomerInput = {
  customerType: "Individual" | "Corporate";
  fullName: string;
  phone: string;
  secondaryPhone?: string;
  email?: string;
  address?: string;
  taxOffice?: string;
  taxNumber?: string;
  notes?: string;
};

export type CustomerDetails = {
  id: string;
  customerType: CustomerInput["customerType"];
  fullName: string;
  phone: string;
  secondaryPhone: string | null;
  email: string | null;
  address: string | null;
  taxOffice: string | null;
  taxNumber: string | null;
  notes: string | null;
};

export async function createCustomer(input: CustomerInput): Promise<void> {
  await apiClient.post("/customers", input);
}

export async function getCustomer(id: string, signal: AbortSignal) {
  const { data } = await apiClient.get<CustomerDetails>(
    `/customers/${id}`, { signal },
  );
  return data;
}

export async function updateCustomer(id: string, input: CustomerInput): Promise<void> {
  await apiClient.put(`/customers/${id}`, input);
}
