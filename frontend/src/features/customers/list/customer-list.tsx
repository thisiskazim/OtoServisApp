"use client";

import Link from "next/link";
import { useEffect, useState, type FormEvent } from "react";
import { ChevronLeft, ChevronRight, ContactRound, Download, Search, UserRoundPlus, X } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { NativeSelect } from "@/components/ui/native-select";
import { Skeleton } from "@/components/ui/skeleton";
import type { PagedResponse } from "@/lib/api/pagination";
import { readApiProblem } from "@/lib/api/problem";
import { listCustomers, type CustomerListItem, type CustomerListOrder, type CustomerListQuery } from "../customer-api";
import { CustomerSegments } from "./customer-segments";
import { downloadCustomerPage } from "./download-customer-page";
import { CustomerTable } from "./customer-table";

export function CustomerList() {
  const [draft, setDraft] = useState("");
  const [query, setQuery] = useState<CustomerListQuery>({ search: "", segment: "All", order: "NameAscending", page: 1, pageSize: 25 });
  const [result, setResult] = useState<PagedResponse<CustomerListItem> | null>(null);
  const [error, setError] = useState("");

  function request(next: CustomerListQuery) {
    setError("");
    setResult(null);
    setQuery(next);
  }

  useEffect(() => {
    const controller = new AbortController();
    async function load() {
      try {
        const data = await listCustomers(query, controller.signal);
        if (controller.signal.aborted) return;
        const last = Math.max(1, Math.ceil(data.totalCount / data.pageSize));
        if (data.page > last) {
          setQuery({ ...query, page: last });
          return;
        }
        setResult(data);
      } catch (e) {
        if (controller.signal.aborted) return;
        const problem = readApiProblem(e);
        setError(problem.detail || problem.title || "Müşteriler yüklenemedi.");
      }
    }
    void load();
    return () => controller.abort();
  }, [query]);

  function search(event: FormEvent) {
    event.preventDefault();
    request({ ...query, page: 1, search: draft.trim() });
  }

  function clearSearch() {
    setDraft("");
    request({ ...query, search: "", page: 1 });
  }

  const pageCount = result ? Math.max(1, Math.ceil(result.totalCount / result.pageSize)) : 1;
  const start = result && result.totalCount > 0 ? (result.page - 1) * result.pageSize + 1 : 0;

  return (
    <section className="mx-auto grid w-full min-w-0 gap-4 sm:gap-5">
      <header className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-3xl font-semibold tracking-tight sm:text-4xl">Müşteriler</h1>
        <Button asChild className="h-11"><Link href="/musteriler/yeni"><UserRoundPlus />Yeni müşteri</Link></Button>
      </header>

      <CustomerSegments selected={query.segment} onSelect={segment => {
        if (segment !== query.segment) request({ ...query, segment, page: 1 });
      }} />

      <Card className="@container min-w-0 gap-0 overflow-hidden rounded-2xl py-0 shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-2 border-b bg-secondary/30 px-4 py-3 sm:px-5">
          <div className="flex items-center gap-2">
            <span className="grid size-8 place-items-center rounded-lg bg-secondary text-primary"><ContactRound className="size-4" /></span>
            <h2 className="font-semibold">Müşteri listesi</h2>
            {result && <span className="rounded-full bg-primary px-2 py-0.5 text-xs font-semibold tabular-nums text-primary-foreground">{result.totalCount.toLocaleString("tr-TR")}</span>}
          </div>
          <Button type="button" variant="outline" className="h-11" disabled={!result?.items.length}
            onClick={() => result && downloadCustomerPage(result.items, result.page)}><Download />Sayfayı indir (CSV)</Button>
        </div>
        <form role="search" onSubmit={search} className="grid grid-cols-[minmax(0,1fr)_auto] items-end gap-2 p-4 @[40rem]:grid-cols-[minmax(0,1fr)_auto_auto] sm:px-5">
          <div className="relative col-span-2 min-w-0 @[40rem]:col-span-1">
            <label htmlFor="customer-search" className="sr-only">İsim, telefon veya e-posta ile ara</label>
            <Search aria-hidden="true" className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
            <Input id="customer-search" value={draft} onChange={e => setDraft(e.target.value)}
              maxLength={100} placeholder="İsim, telefon veya e-posta ara" className="h-11 pl-9 pr-11" />
            {(draft || query.search) && <Button type="button" size="icon" variant="ghost" aria-label="Aramayı temizle"
              onClick={clearSearch} className="absolute right-0 top-0 size-11"><X /></Button>}
          </div>
          <label className="min-w-0">
            <span className="sr-only">Sıralama</span>
            <NativeSelect value={query.order} className="h-11" onChange={e => request({ ...query, order: e.target.value as CustomerListOrder, page: 1 })}>
              <option value="NameAscending">Ada göre (A–Z)</option>
              <option value="NewestFirst">En yeni kayıtlar</option>
            </NativeSelect>
          </label>
          <Button type="submit" className="h-11"><Search />Ara</Button>
        </form>

        {error ? (
          <div className="grid justify-items-center gap-4 border-t px-5 py-12">
            <p role="alert" className="text-sm text-destructive">{error}</p>
            <Button variant="outline" onClick={() => request({ ...query })}>Tekrar dene</Button>
          </div>
        ) : !result ? (
          <div role="status" className="grid gap-4 border-t p-5">
            <span className="sr-only">Müşteriler yükleniyor</span>
            {[1, 2, 3].map(row => <Skeleton key={row} className="h-10 w-full" />)}
          </div>
        ) : !result.items.length ? (
          <div role="status" className="grid justify-items-center gap-3 border-t px-5 py-14 text-center">
            <ContactRound className="size-8 text-primary" aria-hidden="true" />
            <p className="font-medium">{query.search || query.segment !== "All" ? "Seçtiğiniz ölçütlere uygun müşteri bulunamadı." : "Henüz müşteri kaydı yok."}</p>
            {(query.search || query.segment !== "All") && <Button variant="link" onClick={() => { setDraft(""); request({ ...query, search: "", segment: "All", page: 1 }); }}>Tüm müşterileri göster</Button>}
          </div>
        ) : <CustomerTable customers={result.items} />}

        <footer className="flex flex-wrap items-center justify-between gap-3 border-t px-4 py-3 text-sm sm:px-5">
          <span role="status" className="text-muted-foreground">
            {result && (result.totalCount ? `${start}–${start + result.items.length - 1} / ${result.totalCount} müşteri` : "0 müşteri")}
          </span>
          <div className="flex flex-wrap items-center gap-2">
            <label htmlFor="customer-page-size" className="text-xs text-muted-foreground">Sayfada</label>
            <NativeSelect id="customer-page-size" className="h-11 w-auto" value={query.pageSize}
              onChange={e => request({ ...query, pageSize: Number(e.target.value), page: 1 })}>
              {[25, 50, 100].map(size => <option key={size} value={size}>{size}</option>)}
            </NativeSelect>
            <Button variant="outline" size="icon" className="size-11" aria-label="Önceki sayfa" disabled={!result || query.page <= 1}
              onClick={() => request({ ...query, page: query.page - 1 })}><ChevronLeft /></Button>
            <Button variant="outline" size="icon" className="size-11" aria-label="Sonraki sayfa" disabled={!result || query.page >= pageCount}
              onClick={() => request({ ...query, page: query.page + 1 })}><ChevronRight /></Button>
          </div>
        </footer>
      </Card>
    </section>
  );
}
