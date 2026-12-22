"use client";

import { useEffect, useState } from "react";
import axios from "axios";
import { Button } from "@/components/ui/button";
import { getCustomer } from "@/features/customers/customer-api";
import { getVehicle, type Vehicle } from "../api/vehicle-api";
import type { CustomerOption } from "./customer-picker";
import { VehicleForm } from "./vehicle-form";

export function EditVehicle({ id, initialQrKey }: { id: string; initialQrKey?: string }) {
  const [data, setData] = useState<{ vehicle: Vehicle; customer: CustomerOption } | null>(null);
  const [error, setError] = useState("");
  const [attempt, setAttempt] = useState(0);
  useEffect(() => {
    const ctrl = new AbortController();
    async function load() {
      try {
        const vehicle = await getVehicle(id, ctrl.signal);
        const customer = await getCustomer(vehicle.customerId, ctrl.signal);
        if (!ctrl.signal.aborted) setData({ vehicle, customer });
      } catch (e) {
        if (ctrl.signal.aborted) return;
        setError(axios.isAxiosError(e) && e.response?.status === 404 ? "Araç veya bağlı müşteri bulunamadı." : "Araç bilgileri yüklenemedi.");
      }
    }
    void load();
    return () => ctrl.abort();
  }, [id, attempt]);

  if (error) return <div role="alert" className="grid justify-items-start gap-3"><p>{error}</p><Button variant="outline" onClick={() => { setError(""); setAttempt(a => a + 1); }}>Tekrar dene</Button></div>;
  if (!data) return <p role="status" className="text-sm text-muted-foreground">Araç bilgileri yükleniyor…</p>;
  return <VehicleForm vehicle={data.vehicle} initialCustomer={data.customer} initialQrKey={initialQrKey} />;
}
