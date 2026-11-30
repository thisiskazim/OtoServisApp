import axios from "axios";
import { clearSession, getSession } from "@/lib/auth/session";

export const apiClient = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_BASE_URL || "/api/v1",
  timeout: 15_000,
  headers: { Accept: "application/json, application/problem+json" },
});

apiClient.interceptors.request.use((config) => {
  const isPublicAuth = config.url === "/auth/login" || config.url === "/auth/register";
  const session = getSession();

  if (session && !isPublicAuth) {
    config.headers.set("Authorization", `Bearer ${session.accessToken}`);
  } else {
    config.headers.delete("Authorization");
  }

  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error: unknown) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      const session = getSession();
      const sentToken = error.config?.headers.get("Authorization");

      // Eski bir isteğin yanıtı yeni açılmış oturumu kapatmamalı.
      if (session && sentToken === `Bearer ${session.accessToken}`) {
        clearSession();
      }
    }

    return Promise.reject(error);
  },
);
