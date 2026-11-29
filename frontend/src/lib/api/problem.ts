// lib/api/problem.ts
import axios from "axios";

type ApiProblem = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

export function readApiProblem(error: unknown): ApiProblem {
  if (axios.isAxiosError<ApiProblem>(error) && error.response?.data) {
    return error.response.data;
  }

  return { title: "Sunucuya ulaşılamadı. Lütfen tekrar deneyin." };
}
