"use client";

import Link from "next/link";
import { useEffect, useState, type FormEvent } from "react";
import { CarFront, ChevronLeft, ChevronRight, Pencil, Plus, Search } from "lucide-react";
import { Card } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { NativeSelect } from "@/components/ui/native-select";
import { Skeleton } from "@/components/ui/skeleton";
import { Table, TableCell, TableHead } from "@/components/ui/table";
import { readApiProblem } from "@/lib/api/problem";
import type { PagedResponse } from "@/lib/api/pagination";
import { listVehicles, vinPattern, type Vehicle } from "../api/vehicle-api";

type Query = { page: number; size: number; vin: string };
const numberFormat = new Intl.NumberFormat("tr-TR");

export function VehicleList({ notice }: { notice?: string }) {
  const [draft, setDraft] = useState("");
  const [query, setQuery] = useState<Query>({ page: 1, size: 25, vin: "" });
  const [result, setResult] = useState<PagedResponse<Vehicle> | null>(null);
  const [error, setError] = useState("");
  const [fieldError, setFieldError] = useState("");

  function request(next: Query) {
    setResult(null);
    setError("");
    setQuery(next);
  }

  useEffect(() => {
    const ctrl = new AbortController();
    listVehicles(query.page, query.size, query.vin, ctrl.signal).then(data => {
      if (ctrl.signal.aborted) return;
      const last = Math.max(1, Math.ceil(data.totalCount / data.pageSize));
      if (data.page > last) setQuery({ ...query, page: last });
      else setResult(data);
    }).catch(e => {
      if (ctrl.signal.aborted) return;
      const problem = readApiProblem(e);
      setError(problem.detail || problem.title || "Araçlar yüklenemedi.");
    });
    return () => ctrl.abort();
  }, [query]);

  function search(e: FormEvent) {
    e.preventDefault();
    const vin = draft.trim().toUpperCase();
    if (vin && !vinPattern.test(vin)) {
      setFieldError("Aramak için 17 karakterlik şasi numarasını girin.");
      return;
    }
    setFieldError("");
    request({ ...query, vin, page: 1 });
  }

  function clear() {
    setDraft("");
    setFieldError("");
    request({ ...query, vin: "", page: 1 });
  }

  const pages = result ? Math.max(1, Math.ceil(result.totalCount / result.pageSize)) : 1;
  const start = result && result.items.length ? (result.page - 1) * result.pageSize + 1 : 0;

  return <section className="mx-auto grid w-full min-w-0 gap-4 sm:gap-5">
    <header className="flex flex-wrap items-center justify-between gap-3">
      <h1 className="text-3xl font-semibold tracking-tight sm:text-4xl">Araçlar</h1>
      <Button asChild className="h-11"><Link href="/araclar/yeni"><Plus />Araç ekle</Link></Button>
    </header>
    {notice && <p role="status" className="rounded-lg bg-secondary px-4 py-3 text-sm font-medium text-primary">{notice}</p>}
    <Card className="min-w-0 gap-0 overflow-hidden rounded-2xl py-0 shadow-sm">
      <header className="flex items-center gap-2 border-b bg-secondary/30 px-4 py-3 sm:px-5">
        <span className="grid size-8 place-items-center rounded-lg bg-secondary text-primary"><CarFront className="size-4" /></span>
        <h2 className="font-semibold">Araç listesi</h2>
        {result && <span className="rounded-full bg-primary px-2 py-0.5 text-xs font-semibold text-primary-foreground">{numberFormat.format(result.totalCount)}</span>}
      </header>
      <form role="search" onSubmit={search} className="grid gap-2 border-b p-4 sm:px-5">
        <div className="flex flex-wrap gap-2">
          <div className="relative min-w-0 flex-auto sm:max-w-lg">
            <label htmlFor="vehicle-search" className="sr-only">Şasi numarası</label>
            <Search aria-hidden="true" className="absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground" />
            <Input id="vehicle-search" className="h-11 pl-9" placeholder="Şasi numarasıyla ara" maxLength={17}
              value={draft} autoCapitalize="characters" spellCheck={false} aria-invalid={!!fieldError}
              aria-describedby={fieldError ? "vin-search-error" : undefined} onChange={e => { setDraft(e.target.value); setFieldError(""); }} />
          </div>
          <Button type="submit" variant="secondary" className="h-11">Ara</Button>
          {(draft || query.vin) && <Button type="button" variant="ghost" className="h-11" onClick={clear}>Temizle</Button>}
        </div>
        {fieldError && <p role="alert" id="vin-search-error" className="text-sm text-destructive">{fieldError}</p>}
      </form>
      {error ? <div className="grid justify-items-center gap-3 p-8"><p role="alert">{error}</p>
        <Button variant="outline" onClick={() => request({ ...query })}>Tekrar dene</Button></div>
        : !result ? <div role="status" className="grid gap-3 p-4"><span className="sr-only">Araçlar yükleniyor</span><Skeleton className="h-12" /><Skeleton className="h-12" /></div>
        : !result.items.length ? <div className="grid justify-items-center gap-3 p-10 text-center">
          <CarFront aria-hidden="true" className="size-7 text-primary" />
          <p role="status">{query.vin ? "Bu şasi numarasıyla kayıtlı araç bulunamadı." : "Henüz kayıtlı araç yok."}</p>
          {query.vin && <Button variant="link" onClick={clear}>Tüm araçları göster</Button>}
        </div> : <Table aria-label="Araç listesi" className="whitespace-nowrap">
          <thead><tr>{["Plaka", "Marka / Model", "Model yılı", "Kilometre", "Şasi numarası", "İşlem"].map(title => <TableHead key={title} className="px-4 last:text-right">{title}</TableHead>)}</tr></thead>
          <tbody>{result.items.map(v => <tr key={v.id} className="hover:bg-secondary/30 focus-within:bg-secondary/30">
            <TableCell className="px-4"><Link href={`/araclar/${v.id}/duzenle`} className="inline-flex min-h-11 items-center font-semibold tracking-wide text-primary hover:underline">{v.plateNumber}</Link></TableCell>
            <TableCell className="px-4"><span className="block max-w-72 truncate" title={`${v.brand} ${v.model}`}>{v.brand} {v.model}</span></TableCell>
            <TableCell className="px-4 tabular-nums">{v.modelYear ?? "—"}</TableCell>
            <TableCell className="px-4 tabular-nums">{v.currentKm == null ? "—" : numberFormat.format(v.currentKm) + " km"}</TableCell>
            <TableCell className="px-4 text-muted-foreground">{v.vin ?? "—"}</TableCell>
            <TableCell className="px-4 text-right"><Button asChild variant="outline" size="icon" className="size-11"><Link href={`/araclar/${v.id}/duzenle`} aria-label={`${v.plateNumber} plakalı aracı düzenle`}><Pencil /></Link></Button></TableCell>
          </tr>)}</tbody>
        </Table>}
      <footer className="flex flex-wrap items-center justify-between gap-3 border-t px-4 py-3 text-sm">
        <span role="status" className="text-muted-foreground">{result && (start ? `${start}–${start + result.items.length - 1} / ${result.totalCount} araç` : "0 araç")}</span>
        <div className="flex flex-wrap items-center gap-2">
          <label htmlFor="vehicle-page-size">Sayfada</label>
          <NativeSelect id="vehicle-page-size" className="h-11 w-auto" value={query.size} onChange={e => request({ ...query, page: 1, size: Number(e.target.value) })}>
            {[25, 50, 100].map(n => <option key={n} value={n}>{n}</option>)}
          </NativeSelect>
          <Button variant="outline" size="icon" className="size-11" aria-label="Önceki sayfa" disabled={!result || query.page <= 1} onClick={() => request({ ...query, page: query.page - 1 })}><ChevronLeft /></Button>
          <Button variant="outline" size="icon" className="size-11" aria-label="Sonraki sayfa" disabled={!result || query.page >= pages} onClick={() => request({ ...query, page: query.page + 1 })}><ChevronRight /></Button>
        </div>
      </footer>
    </Card>
  </section>;
}
