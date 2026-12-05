import { Card, CardContent } from "@/components/ui/card";
import { EditCustomer } from "@/features/customers/edit/edit-customer";

export default async function EditCustomerPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  return (
    <section className="grid w-full max-w-3xl gap-6">
      <h1 className="text-2xl font-semibold tracking-tight sm:text-3xl">
        Müşteriyi düzenle
      </h1>
      <Card className="shadow-none">
        <CardContent>
          <EditCustomer key={id} id={id} />
        </CardContent>
      </Card>
    </section>
  );
}
