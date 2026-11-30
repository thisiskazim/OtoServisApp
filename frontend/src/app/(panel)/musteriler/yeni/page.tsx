import { Card, CardContent } from "@/components/ui/card";
import { CustomerForm } from "@/features/customers/create/customer-form";

export default function NewCustomerPage() {
  return (
    <section className="grid w-full max-w-3xl gap-6">
      <h1 className="text-2xl font-semibold tracking-tight sm:text-3xl">Müşteri ekle</h1>
      <Card className="shadow-none">
        <CardContent>
          <CustomerForm />
        </CardContent>
      </Card>
    </section>
  );
}
