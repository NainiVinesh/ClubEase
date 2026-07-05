import { AuthGuard } from "@/components/layout/AuthGuard";
import { OverviewDashboard } from "@/features/dashboard/OverviewDashboard";

export default function FacultyDashboardPage() {
  return (
    <AuthGuard allow={["FacultyCoordinator"]}>
      <OverviewDashboard
        title="Faculty Overview"
        description="Review events and monitor your club's activity."
      />
    </AuthGuard>
  );
}
