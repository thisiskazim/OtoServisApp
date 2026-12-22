import Link from "next/link";
import { ArrowLeft } from "lucide-react";
import { Card, CardContent } from "@/components/ui/card";
import { VehicleForm } from "./vehicle-form";
import { EditVehicle } from "./edit-vehicle";

export function VehicleFormPage({ id, initialQrKey }: { id?: string; initialQrKey?: string }) {
  return <section className="mx-auto grid w-full max-w-3xl gap-4">
    <Link href="/araclar" className="inline-flex min-h-10 w-fit items-center gap-2 text-sm font-medium text-primary hover:underline"><ArrowLeft className="size-4" />Araç listesi</Link>
    <h1 className="text-3xl font-semibold tracking-tight">{id ? "Aracı düzenle" : "Araç ekle"}</h1>
    <Card className="shadow-none"><CardContent>{id ? <EditVehicle key={id} id={id} initialQrKey={initialQrKey} /> : <VehicleForm />}</CardContent></Card>
  </section>;
}
