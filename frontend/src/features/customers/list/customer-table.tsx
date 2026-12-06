import Link from "next/link";
import { Building2, Pencil, UserRound } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Table, TableCell, TableHead } from "@/components/ui/table";
import type { CustomerListItem } from "../customer-api";

const dateFormat = new Intl.DateTimeFormat("tr-TR", {
  day: "numeric", month: "short", year: "numeric", timeZone: "Europe/Istanbul",
});

function identity(customer: CustomerListItem) {
  const words = customer.fullName.trim().split(/\s+/);
  const initials = (words[0].charAt(0) + (words.length > 1 ? words[words.length - 1].charAt(0) : "")).toLocaleUpperCase("tr-TR");
  const corporate = customer.customerType === "Corporate";
  return {
    href: `/musteriler/${customer.id}/duzenle`,
    avatar: <span aria-hidden="true" className={`grid size-10 shrink-0 place-items-center rounded-xl text-xs font-semibold tracking-wide ${corporate ? "bg-[var(--plum-surface)] text-[var(--plum-ink)]" : "bg-[var(--sky-surface)] text-[var(--sky-ink)]"}`}>{initials}</span>,
    type: <span className="inline-flex items-center gap-1.5 whitespace-nowrap rounded-full border bg-muted/50 px-2 py-0.5 text-xs font-medium">
      {corporate ? <Building2 aria-hidden="true" className="size-3"/> : <UserRound aria-hidden="true" className="size-3"/>}
      {corporate ? "Kurumsal" : "Bireysel"}
    </span>,
    date: <time dateTime={customer.createdAt}>{dateFormat.format(new Date(customer.createdAt))}</time>,
    phone: customer.phone.replace(/^(\d{4})(\d{3})(\d{2})(\d{2})$/, "$1 $2 $3 $4"),
  };
}

export function CustomerTable({ customers }: { customers: CustomerListItem[] }) {
  return (
    <Table aria-label="Müşteri listesi" className="whitespace-nowrap">
      <thead><tr>
        {["Müşteri", "Telefon", "E-posta", "Müşteri tipi", "Kayıt tarihi", "İşlem"].map(title =>
          <TableHead key={title} className="px-4 text-xs font-semibold last:text-right">{title}</TableHead>)}
      </tr></thead>
      <tbody>
        {customers.map(c => {
          const row = identity(c);
          return <tr key={c.id} className="transition-colors focus-within:bg-secondary/30 hover:bg-secondary/30">
            <TableCell className="px-4"><div className="flex items-center gap-3">
              {row.avatar}<Link href={row.href} className="max-w-64 truncate font-semibold hover:underline" title={c.fullName}>{c.fullName}</Link>
            </div></TableCell>
            <TableCell className="px-4">
              <a href={`tel:${c.phone}`} className="whitespace-nowrap tabular-nums hover:underline">{row.phone}</a>
            </TableCell>
            <TableCell className="px-4 text-muted-foreground">
              {c.email ? <a href={`mailto:${c.email}`} title={c.email} className="block max-w-72 truncate hover:underline">{c.email}</a> : "—"}
            </TableCell>
            <TableCell className="px-4">{row.type}</TableCell>
            <TableCell className="whitespace-nowrap px-4 text-muted-foreground">{row.date}</TableCell>
            <TableCell className="px-4 text-right"><Button asChild size="icon" variant="outline" className="size-11"><Link href={row.href} aria-label={`${c.fullName} kaydını düzenle`}><Pencil /></Link></Button></TableCell>
          </tr>;
        })}
      </tbody>
    </Table>
  );
}
