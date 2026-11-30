import {
  LayoutDashboard,
  Columns3,
  Wrench,
  CalendarClock,
  Users,
  Car,
  Wallet,
  Banknote,
  Package,
  Truck,
  FileText,
  Settings,
  type LucideIcon,
} from "lucide-react";

type MenuItem = {
  title: string;
  icon: LucideIcon;
  href?: string;
};

type MenuGroup = {
  title: string;
  items: MenuItem[];
};

export const menuGroups: MenuGroup[] = [
  {
    title: "Genel",
    items: [
      {
        title: "Ana sayfa",
        icon: LayoutDashboard,
        href: "/anasayfa",
      },
      { title: "İş panosu", icon: Columns3, href: "/is-panosu" },
    ],
  },
  {
    title: "Servis",
    items: [
      { title: "Servis kabul / İş emirleri", icon: Wrench, href: "/is-emirleri" },
      { title: "Bakım hatırlatmaları", icon: CalendarClock, href: "/bakim-hatirlatmalari" },
    ],
  },
  {
    title: "Kayıtlar",
    items: [
      { title: "Müşteriler", icon: Users, href: "/musteriler/yeni" },
      { title: "Araçlar", icon: Car, href: "/aracclar" },
    ],
  },
  {
    title: "Finans ve stok",
    items: [
      { title: "Müşteri bakiyeleri", icon: Wallet, href: "/musteri-bakiyeleri" },
      { title: "Kasa ve tahsilatlar", icon: Banknote, href: "/kasa-ve-tahsilatlar" },
      { title: "Stok / Parçalar", icon: Package, href: "/stok-parcalar" },
      { title: "Tedarikçiler", icon: Truck, href: "/tedarikciler" },
      { title: "Teklifler", icon: FileText, href: "/teklifler" },
    ],
  },
  {
    title: "Yönetim",
    items: [{ title: "Ayarlar", icon: Settings, href: "/ayarlar" }],
  },
];
