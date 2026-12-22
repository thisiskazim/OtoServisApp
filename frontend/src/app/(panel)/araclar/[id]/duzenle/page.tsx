import { VehicleFormPage } from "@/features/vehicles/form/vehicle-form-page";

export default async function EditVehiclePage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ qr?: string | string[] }>;
}) {
  const [{ id }, { qr }] = await Promise.all([params, searchParams]);
  return <VehicleFormPage id={id} initialQrKey={typeof qr === "string" ? qr : undefined} />;
}
