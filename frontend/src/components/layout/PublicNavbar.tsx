"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { GraduationCap } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useAuth } from "@/hooks/useAuth";
import { dashboardPath } from "@/utils/status";
import { cn } from "@/utils/cn";

const links = [
  { href: "/", label: "Home" },
  { href: "/events", label: "Events" },
  { href: "/recruitment", label: "Recruitment" },
];

export function PublicNavbar() {
  const pathname = usePathname();
  const { user, isAuthenticated } = useAuth();

  return (
    <header className="sticky top-0 z-40 border-b bg-card/80 backdrop-blur">
      <div className="container flex h-16 items-center justify-between">
        <Link href="/" className="flex items-center gap-2 font-bold text-lg">
          <GraduationCap className="h-6 w-6 text-primary" />
          <span>ClubEase</span>
        </Link>

        <nav className="hidden items-center gap-1 md:flex">
          {links.map((link) => (
            <Link
              key={link.href}
              href={link.href}
              className={cn(
                "rounded-md px-3 py-2 text-sm font-medium text-muted-foreground transition-colors hover:text-foreground",
                pathname === link.href && "text-foreground"
              )}
            >
              {link.label}
            </Link>
          ))}
        </nav>

        <div className="flex items-center gap-2">
          {isAuthenticated && user ? (
            <Button asChild size="sm">
              <Link href={dashboardPath(user.role)}>Dashboard</Link>
            </Button>
          ) : (
            <Button asChild size="sm">
              <Link href="/login">Staff Login</Link>
            </Button>
          )}
        </div>
      </div>
    </header>
  );
}
