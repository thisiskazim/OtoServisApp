import type { Metadata } from "next";
import type { ReactNode } from "react";
import { GeistSans } from "geist/font/sans";
import "./globals.css";

export const metadata: Metadata = { title: "OtoServisApp" };

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="tr" className={GeistSans.variable}>
      <body>{children}</body>
    </html>
  );
}
