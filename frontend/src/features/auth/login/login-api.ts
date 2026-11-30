import { apiClient } from "@/lib/api/client";
import { saveSession } from "@/lib/auth/session";

export type LoginInput = {
  email: string;
  password: string;
};

type LoginResponse = {
  accessToken: string;
  tokenType: "Bearer";
  expiresIn: number;
};

export async function login(input: LoginInput): Promise<void> {
  const { data } = await apiClient.post<LoginResponse>("/auth/login", input);
  saveSession(data.accessToken);
}
