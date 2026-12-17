import { VehicleFormPage } from "@/features/vehicles/form/vehicle-form-page";

export default async function EditVehiclePage({ params }: { params: Promise<{ id: string }> }) {
  const { id } = await params;
  return <VehicleFormPage id={id} />;
}
