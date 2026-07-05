"use client";

import { useEffect, useState } from "react";
import { toast } from "sonner";
import { PageLoader } from "@/components/ui/spinner";
import { PageHeader } from "@/components/shared/PageHeader";
import { StatGrid } from "@/features/dashboard/StatGrid";
import { DashboardCharts } from "@/features/dashboard/DashboardCharts";
import { dashboardService } from "@/services/dashboard.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { Dashboard } from "@/types";

export function OverviewDashboard({ title, description }: { title: string; description?: string }) {
  const [data, setData] = useState<Dashboard | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    (async () => {
      try {
        setData(await dashboardService.get());
      } catch (error) {
        toast.error(getApiErrorMessage(error));
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  if (loading) return <PageLoader label="Loading dashboard..." />;
  if (!data) return null;

  return (
    <div className="space-y-6">
      <PageHeader title={title} description={description} />
      <StatGrid stats={data.stats} />
      <DashboardCharts
        eventsByStatus={data.eventsByStatus}
        registrationsByClub={data.registrationsByClub}
      />
    </div>
  );
}
