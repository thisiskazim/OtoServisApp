import { useEffect, useState } from "react";
import { Building2, Check, MailMinus, UserRound, UsersRound } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { getCustomerSummary, type CustomerSegment, type CustomerSummary } from "../customer-api";

const segments = [
  { value: "All", key: "total", label: "Tüm müşteriler", Icon: UsersRound, color: "bg-secondary text-primary" },
  { value: "Individual", key: "individual", label: "Bireysel", Icon: UserRound, color: "bg-[var(--sky-surface)] text-[var(--sky-ink)]" },
  { value: "Corporate", key: "corporate", label: "Kurumsal", Icon: Building2, color: "bg-[var(--plum-surface)] text-[var(--plum-ink)]" },
  { value: "WithoutEmail", key: "withoutEmail", label: "E-postası eksik", Icon: MailMinus, color: "bg-[var(--amber-surface)] text-[var(--amber-ink)]" },
] as const;

export function CustomerSegments({ selected, onSelect }: {
  selected: CustomerSegment;
  onSelect: (segment: CustomerSegment) => void;
}) {
  const [summary, setSummary] = useState<CustomerSummary | null>(null);
  const [failed, setFailed] = useState(false);
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const controller = new AbortController();
    getCustomerSummary(controller.signal)
      .then(data => { if (!controller.signal.aborted) setSummary(data); })
      .catch(() => { if (!controller.signal.aborted) setFailed(true); });
    return () => controller.abort();
  }, [attempt]);

  return (
    <section aria-label="Müşteri grupları" className="grid gap-2">
      <div className="grid grid-cols-2 gap-2.5 sm:gap-3 xl:grid-cols-4">
        {segments.map(({ value, key, Icon, label, color }) => (
          <button key={value} type="button" aria-pressed={selected === value} onClick={() => onSelect(value)}
            className="relative flex min-w-0 flex-col items-start gap-2 rounded-xl border bg-card p-3 text-left transition-colors hover:border-ring focus-visible:outline-2 focus-visible:outline-ring aria-pressed:border-primary aria-pressed:bg-secondary/40 sm:flex-row sm:items-center sm:gap-3 sm:p-4">
            <span className={`grid size-9 shrink-0 place-items-center rounded-xl sm:size-11 ${color}`}><Icon className="size-5" aria-hidden="true" /></span>
            <span className="flex min-w-0 flex-col gap-0.5">
              {summary ? <strong className="text-2xl leading-none font-semibold tabular-nums">{summary[key].toLocaleString("tr-TR")}</strong>
                : failed ? <span aria-label="Sayı alınamadı">—</span> : <Skeleton className="h-6 w-8" />}
              <span className="text-sm font-medium text-muted-foreground">{label}</span>
            </span>
            {selected === value && <Check aria-hidden="true" className="absolute right-2 top-2 size-3.5 text-primary" />}
          </button>
        ))}
      </div>
      {failed && <div role="status" className="flex items-center gap-2 text-sm text-muted-foreground">
        Özet sayıları yüklenemedi.
        <Button variant="link" onClick={() => { setFailed(false); setAttempt(attempt + 1); }}>Tekrar dene</Button>
      </div>}
    </section>
  );
}
