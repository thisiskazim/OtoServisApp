"use client";

import Link from "next/link";
import { useEffect, useState } from "react";
import { UserRound } from "lucide-react";
import { Button } from "@/components/ui/button";
import { TextField } from "@/components/forms/text-field";
import { listCustomers, type CustomerListItem } from "@/features/customers/customer-api";

export type CustomerOption = Pick<CustomerListItem, "id" | "fullName" | "phone">;

export function CustomerPicker({ selected, onSelect, error }: {
  selected: CustomerOption | null;
  onSelect: (value: CustomerOption) => void;
  error?: string;
}) {
  const [open, setOpen] = useState(!selected);
  const [term, setTerm] = useState("");
  const [items, setItems] = useState<CustomerOption[]>([]);
  const [state, setState] = useState<"loading" | "ready" | "error">("loading");
  const [attempt, setAttempt] = useState(0);
  const [more, setMore] = useState(false);

  useEffect(() => {
    if (!open) return;
    const controller = new AbortController();
    const timer = window.setTimeout(async () => {
      try {
        const result = await listCustomers({ page: 1, pageSize: 8, segment: "All", order: "NameAscending", search: term.trim() }, controller.signal);
        if (controller.signal.aborted) return;
        setItems(result.items);
        setMore(result.totalCount > result.items.length);
        setState("ready");
      } catch {
        if (!controller.signal.aborted) setState("error");
      }
    }, 180);
    return () => { window.clearTimeout(timer); controller.abort(); };
  }, [open, term, attempt]);

  return <section className="grid gap-2" aria-label="Müşteri seçimi">
    {selected && <div className="flex flex-wrap items-center justify-between gap-2 rounded-lg border bg-secondary/30 px-3 py-2">
      <span className="flex min-w-0 items-center gap-3"><UserRound aria-hidden="true" className="size-5 shrink-0 text-primary" />
        <span className="min-w-0"><span className="block break-words font-medium">{selected.fullName}</span>
          <span className="text-sm text-muted-foreground">{selected.phone}</span></span>
      </span>
      <Button type="button" variant="ghost" aria-expanded={open} onClick={() => { setOpen(!open); setState("loading"); setTerm(""); }}>
        {open ? "Kapat" : "Müşteriyi değiştir"}
      </Button>
    </div>}
    {open && <>
      <TextField id="customer-search" label="Müşteri" autoComplete="off" placeholder="Ad, firma veya telefon ara"
        maxLength={100} value={term} onChange={e => { setTerm(e.target.value); setState("loading"); }} error={error} />
      <div className="max-h-44 overflow-y-auto rounded-lg border text-sm">
        {state === "loading" && <p role="status" className="p-3 text-muted-foreground">Müşteriler yükleniyor…</p>}
        {state === "error" && <div role="alert" className="p-3">Müşteriler yüklenemedi. <Button type="button" variant="link" onClick={() => { setState("loading"); setAttempt(a => a + 1); }}>Tekrar dene</Button></div>}
        {state === "ready" && (items.length ? <ul className="divide-y">{items.map(c =>
          <li key={c.id}><button type="button" className="flex min-h-11 w-full flex-wrap items-center justify-between gap-x-3 px-3 py-2 text-left hover:bg-secondary focus-visible:bg-secondary"
            onClick={() => { onSelect(c); setOpen(false); }}>{c.fullName}<span className="text-xs tabular-nums text-muted-foreground">{c.phone}</span></button></li>
        )}</ul> : <p className="p-3">Müşteri bulunamadı. <Link className="font-medium text-primary underline" href="/musteriler/yeni">Yeni müşteri ekle</Link></p>)}
      </div>
      {state === "ready" && more && <p className="text-xs text-muted-foreground">Diğer müşterileri bulmak için ad veya telefon yazın.</p>}
    </>}
    {!open && error && <p role="alert" className="text-sm text-destructive">{error}</p>}
  </section>;
}
