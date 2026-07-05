"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { PageLoader } from "@/components/ui/spinner";
import { useAuthStore } from "@/store/auth";
import type { UserRole } from "@/types";
import { dashboardPath } from "@/utils/status";

export function AuthGuard({
  children,
  allow,
}: {
  children: React.ReactNode;
  allow?: UserRole[];
}) {
  const router = useRouter();
  const { user, accessToken, hydrated } = useAuthStore();

  const authorized = Boolean(accessToken && user);
  const roleAllowed = !allow || (user ? allow.includes(user.role) : false);

  useEffect(() => {
    if (!hydrated) return;
    if (!authorized) {
      router.replace("/login");
    } else if (!roleAllowed && user) {
      router.replace(dashboardPath(user.role));
    }
  }, [hydrated, authorized, roleAllowed, user, router]);

  if (!hydrated || !authorized || !roleAllowed) {
    return <PageLoader label="Checking access..." />;
  }

  return <>{children}</>;
}
