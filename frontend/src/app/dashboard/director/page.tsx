import { AuthGuard } from "@/components/layout/AuthGuard";
import { OverviewDashboard } from "@/features/dashboard/OverviewDashboard";

export default function DirectorDashboardPage() {
  return (
    <AuthGuard allow={["Director"]}>
      <OverviewDashboard
        title="Director Overview"
        description="Institution-wide clubs, events and registrations at a glance."
      />
    </AuthGuard>
  );
}
