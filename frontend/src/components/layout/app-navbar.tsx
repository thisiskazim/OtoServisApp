"use client";

import { usePathname, useRouter } from "next/navigation";
import { LogOut } from "lucide-react";
import { Button } from "@/components/ui/button";
import { SidebarTrigger } from "@/components/ui/sidebar";
import { clearSession } from "@/lib/auth/session";
import { menuGroups } from "./menu-items";

export function AppNavbar() {
  const pathname = usePathname();
  const router = useRouter();

  const currentItem = menuGroups
    .flatMap((group) => group.items)
    .find((item) => item.href === pathname);

  function logout() {
    clearSession();
    router.replace("/login");
  }

  return (
    <header className="sticky top-0 z-10 flex h-16 shrink-0 items-center justify-between gap-4 border-b bg-card px-4 sm:px-6">
      <div className="flex min-w-0 items-center gap-3">
        <SidebarTrigger aria-label="Menüyü aç veya daralt" />

        <span className="truncate text-sm font-medium">
          {currentItem?.title ?? "Servis paneli"}
        </span>
      </div>

      <Button variant="ghost" size="sm" onClick={logout}>
        <LogOut className="size-4" aria-hidden="true" />
        <span>Çıkış yap</span>
      </Button>
    </header>
  );
}
