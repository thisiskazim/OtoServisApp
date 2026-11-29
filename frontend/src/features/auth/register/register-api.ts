// features/auth/register/register-api.ts
import { apiClient } from "@/lib/api/client";

export type RegisterInput = {
  companyName: string;
  subdomain: string;
  phone: string;
  fullName: string;
  email: string;
  password: string;
};

export async function registerTenant(input: RegisterInput): Promise<void> {
  await apiClient.post("/auth/register", input);
}
