import { VehicleList } from "@/features/vehicles/list/vehicle-list";

export default async function VehiclesPage({ searchParams }: { searchParams: Promise<{ durum?: string }> }) {
  const { durum } = await searchParams;
  const notice = durum === "eklendi" ? "Araç kaydedildi." : durum === "guncellendi" ? "Araç güncellendi." : undefined;
  return <VehicleList notice={notice} />;
}
