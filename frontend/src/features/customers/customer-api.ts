import type { PagedResponse } from "@/lib/api/pagination";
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

export async function createCustomer(input: CustomerInput): Promise<string> {
  const { data } = await apiClient.post<{ id: string }>("/customers", input);
  return data.id;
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

export type CustomerListItem = Pick<CustomerDetails, "id" | "customerType" | "fullName" | "phone" | "email"> & {
  createdAt: string;
};

export type CustomerSegment = "All" | "Individual" | "Corporate" | "WithoutEmail";
export type CustomerListOrder = "NameAscending" | "NewestFirst";
export type CustomerSummary = { total: number; individual: number; corporate: number; withoutEmail: number };

export async function getCustomerSummary(signal: AbortSignal) {
  const { data } = await apiClient.get<CustomerSummary>("/customers/summary", { signal });
  return data;
}

export type CustomerListQuery = {
  segment: CustomerSegment;
  order: CustomerListOrder;
  search: string;
  page: number;
  pageSize: number;
};

export async function listCustomers(query: CustomerListQuery, signal: AbortSignal) {
  const { data } = await apiClient.get<PagedResponse<CustomerListItem>>("/customers", {
    params: { ...query, search: query.search || undefined },
    signal,
  });
  return data;
}
