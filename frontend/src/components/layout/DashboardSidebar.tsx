"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import {
  CalendarDays,
  GraduationCap,
  LayoutDashboard,
  LogOut,
  QrCode,
  Users,
  UserSquare,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks/useAuth";
import type { UserRole } from "@/types";
import { cn } from "@/utils/cn";
import { roleLabel } from "@/utils/status";

interface NavItem {
  href: string;
  label: string;
  icon: React.ComponentType<{ className?: string }>;
}

const navByRole: Record<UserRole, NavItem[]> = {
  Director: [
    { href: "/dashboard/director", label: "Overview", icon: LayoutDashboard },
    { href: "/dashboard/clubs", label: "Clubs", icon: Users },
    { href: "/dashboard/events", label: "Events", icon: CalendarDays },
  ],
  FacultyCoordinator: [
    { href: "/dashboard/faculty", label: "Overview", icon: LayoutDashboard },
    { href: "/dashboard/events", label: "Event Reviews", icon: CalendarDays },
  ],
  ClubPresident: [
    { href: "/dashboard/president", label: "Overview", icon: LayoutDashboard },
    { href: "/dashboard/events", label: "Events", icon: CalendarDays },
    { href: "/dashboard/applications", label: "Applications", icon: UserSquare },
  ],
  ClubMember: [
    { href: "/dashboard/member", label: "Overview", icon: LayoutDashboard },
    { href: "/dashboard/events", label: "Events", icon: CalendarDays },
    { href: "/dashboard/check-in", label: "QR Check-in", icon: QrCode },
  ],
};

export function DashboardSidebar() {
  const pathname = usePathname();
  const { user, logout } = useAuth();
  if (!user) return null;

  const items = navByRole[user.role];

  return (
    <aside className="flex h-full w-64 flex-col border-r bg-card">
      <div className="flex h-16 items-center gap-2 border-b px-6 font-bold">
        <GraduationCap className="h-6 w-6 text-primary" />
        ClubEase
      </div>

      <div className="border-b px-6 py-4">
        <p className="text-sm font-medium">{user.fullName}</p>
        <p className="text-xs text-muted-foreground">{roleLabel[user.role]}</p>
        {user.clubName && (
          <p className="mt-1 text-xs text-primary">{user.clubName}</p>
        )}
      </div>

      <nav className="flex-1 space-y-1 p-3">
        {items.map((item) => {
          const active = pathname === item.href;
          return (
            <Link
              key={item.href}
              href={item.href}
              className={cn(
                "flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium text-muted-foreground transition-colors hover:bg-accent hover:text-foreground",
                active && "bg-primary/10 text-primary"
              )}
            >
              <item.icon className="h-4 w-4" />
              {item.label}
            </Link>
          );
        })}
      </nav>

      <div className="border-t p-3">
        <Button variant="ghost" className="w-full justify-start" onClick={logout}>
          <LogOut className="h-4 w-4" /> Sign out
        </Button>
      </div>
    </aside>
  );
}
