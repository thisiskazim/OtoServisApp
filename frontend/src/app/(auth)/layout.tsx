import type { ReactNode } from "react";
import { Card, CardContent } from "@/components/ui/card";

export default function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <main className="mx-auto grid min-h-svh max-w-2xl content-center gap-6 px-4 py-10 sm:px-8">
      <p className="text-xl font-semibold tracking-tight text-primary">OtoServisApp</p>
      <Card className="shadow-none">
        <CardContent className="px-5 sm:px-8">{children}</CardContent>
      </Card>
    </main>
  );
}
