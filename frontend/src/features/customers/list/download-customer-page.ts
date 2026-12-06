import type { CustomerListItem } from "../customer-api";

export function downloadCustomerPage(customers: CustomerListItem[], page: number) {
  const rows = [
    ["Müşteri", "Telefon", "E-posta", "Tip", "Kayıt tarihi"],
    ...customers.map(customer => [
      customer.fullName, customer.phone, customer.email ?? "",
      customer.customerType === "Corporate" ? "Kurumsal" : "Bireysel",
      new Date(customer.createdAt).toLocaleDateString("tr-TR", { timeZone: "Europe/Istanbul" }),
    ]),
  ];

  function quote(value: string) {
    const safe = /^[\s]*[=+@-]|^[\t\r\n]/.test(value) ? "'" + value : value;
    return '"' + safe.replaceAll('"', '""') + '"';
  }

  const csv = rows.map(row => row.map(quote).join(";")).join("\r\n");
  const url = URL.createObjectURL(new Blob(["\uFEFF", csv], { type: "text/csv;charset=utf-8" }));
  const link = document.createElement("a");
  link.href = url;
  link.download = `musteriler-sayfa-${page}.csv`;
  link.click();
  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}
