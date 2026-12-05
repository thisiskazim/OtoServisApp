"use client";

import { useEffect, useState } from "react";
import axios from "axios";
import { readApiProblem } from "@/lib/api/problem";
import { getCustomer, type CustomerDetails } from "../customer-api";
import { CustomerForm } from "../customer-form";

export function EditCustomer({ id }: { id: string }) {
  const [customer, setCustomer] = useState<CustomerDetails | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    async function loadCustomer() {
      try {
        const data = await getCustomer(id, controller.signal);
        if (!controller.signal.aborted) setCustomer(data);
      } catch (error) {
        if (controller.signal.aborted) return;

        if (axios.isAxiosError(error) && error.response?.status === 404) {
          setError("Müşteri bulunamadı.");
          return;
        }

        const problem = readApiProblem(error);
        setError(problem.detail || problem.title || "Müşteri bilgileri yüklenemedi.");
      }
    }

    void loadCustomer();
    return () => controller.abort();
  }, [id]);

  if (error) return <p role="alert" className="text-destructive">{error}</p>;
  if (!customer) return <p role="status">Müşteri bilgileri yükleniyor…</p>;

  return <CustomerForm customer={customer} />;
}
