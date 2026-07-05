"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { PageLoader } from "@/components/ui/spinner";
import { useAuthStore } from "@/store/auth";
import { dashboardPath } from "@/utils/status";

export default function DashboardIndex() {
  const router = useRouter();
  const { user, hydrated } = useAuthStore();

  useEffect(() => {
    if (hydrated && user) router.replace(dashboardPath(user.role));
  }, [hydrated, user, router]);

  return <PageLoader label="Loading dashboard..." />;
}
