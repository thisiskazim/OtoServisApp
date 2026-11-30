"use client";

import { useEffect, useState, type ReactNode } from "react";
import { useRouter } from "next/navigation";
import { SidebarProvider, SidebarInset } from "@/components/ui/sidebar";
import { clearSession, getSession, sessionEndedEvent } from "@/lib/auth/session";
import { AppSidebar } from "./app-sidebar";
import { AppNavbar } from "./app-navbar";

export function AppShell({ children }: { children: ReactNode }) {
  const router = useRouter();
  const [ready, setReady] = useState(false);

  useEffect(() => {
    let expiryTimer: ReturnType<typeof setTimeout> | undefined;

    function endSession() {
      clearTimeout(expiryTimer);
      setReady(false);
      router.replace("/login");
    }

    function checkSession() {
      clearTimeout(expiryTimer);
      const session = getSession();

      if (!session) {
        clearSession();
        return;
      }

      setReady(true);
      expiryTimer = setTimeout(clearSession, session.expiresAt - Date.now());
    }

    window.addEventListener(sessionEndedEvent, endSession);
    window.addEventListener("focus", checkSession);
    document.addEventListener("visibilitychange", checkSession);
    checkSession();

    return () => {
      clearTimeout(expiryTimer);
      window.removeEventListener(sessionEndedEvent, endSession);
      window.removeEventListener("focus", checkSession);
      document.removeEventListener("visibilitychange", checkSession);
    };
  }, [router]);

  if (!ready) {
    return (
      <main className="grid min-h-svh place-items-center">
        <p role="status" className="text-sm text-muted-foreground">
          Panel açılıyor…
        </p>
      </main>
    );
  }

  return (
    <SidebarProvider>
      <AppSidebar />
      <SidebarInset className="min-w-0 bg-background">
        <AppNavbar />
        <main className="mx-auto w-full max-w-7xl p-4 sm:p-6 lg:p-8">
          {children}
        </main>
      </SidebarInset>
    </SidebarProvider>
  );
}
