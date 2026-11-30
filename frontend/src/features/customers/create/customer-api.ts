import { apiClient } from "@/lib/api/client";

export type CreateCustomerInput = {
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

export async function createCustomer(input: CreateCustomerInput): Promise<void> {
  await apiClient.post("/customers", input);
}
