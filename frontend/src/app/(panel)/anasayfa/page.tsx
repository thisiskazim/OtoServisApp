import {
  Wrench,
  Clock3,
  Car,
  Wallet,
  CalendarClock,
} from "lucide-react";
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
  CardDescription,
} from "@/components/ui/card";

const summaryItems = [
  { title: "Açık iş emri", icon: Wrench },
  { title: "Geciken iş emri", icon: Clock3 },
  { title: "Bugün teslim edilecek", icon: Car },
  { title: "Ödenmemiş tutar", icon: Wallet },
  { title: "Yaklaşan bakım", icon: CalendarClock },
];

export default function DashboardPage() {
  return (
    <div className="grid gap-8">
      <header className="grid gap-2">
        <h1 className="text-2xl font-semibold tracking-tight sm:text-3xl">
          Servisinize genel bakış
        </h1>
        <p className="text-sm text-muted-foreground">
          İş emirleri, tahsilatlar ve yaklaşan bakımlar.
        </p>
      </header>

      <section
        aria-label="Servis özeti"
        className="grid gap-4 sm:grid-cols-2 xl:grid-cols-5"
      >
        {summaryItems.map((item) => (
          <Card key={item.title} className="shadow-none">
            <CardHeader className="flex-row items-start justify-between gap-3">
              <CardTitle className="text-sm font-medium text-muted-foreground">
                {item.title}
              </CardTitle>
              <item.icon
                className="size-4 shrink-0 text-primary"
                aria-hidden="true"
              />
            </CardHeader>

            <CardContent>
              <p
                className="text-3xl font-semibold"
                aria-label="Veri henüz yüklenmedi"
              >
                —
              </p>
            </CardContent>
          </Card>
        ))}
      </section>

      <Card className="shadow-none">
        <CardHeader>
          <CardTitle>İş emirleri</CardTitle>
          <CardDescription>
            Servisteki güncel işlerinizi buradan takip edebilirsiniz.
          </CardDescription>
        </CardHeader>

        <CardContent className="flex flex-col items-center gap-3 py-12 text-center">
          <span className="rounded-xl bg-secondary p-4 text-primary">
            <Wrench className="size-6" aria-hidden="true" />
          </span>
          <p className="font-medium">İş emri ekranı hazırlanıyor</p>
          <p className="max-w-sm text-sm text-muted-foreground">
            İş emri modülü bağlandığında servisinizin kayıtları burada
            listelenecek.
          </p>
        </CardContent>
      </Card>
    </div>
  );
}
