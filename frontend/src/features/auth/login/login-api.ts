import { apiClient } from "@/lib/api/client";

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
  apiClient.defaults.headers.common.Authorization = `${data.tokenType} ${data.accessToken}`;
}
