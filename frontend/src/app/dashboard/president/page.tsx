import { AuthGuard } from "@/components/layout/AuthGuard";
import { OverviewDashboard } from "@/features/dashboard/OverviewDashboard";

export default function PresidentDashboardPage() {
  return (
    <AuthGuard allow={["ClubPresident"]}>
      <OverviewDashboard
        title="President Overview"
        description="Your club's events, registrations and recruitment."
      />
    </AuthGuard>
  );
}
