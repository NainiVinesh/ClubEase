import { AuthGuard } from "@/components/layout/AuthGuard";
import { OverviewDashboard } from "@/features/dashboard/OverviewDashboard";

export default function MemberDashboardPage() {
  return (
    <AuthGuard allow={["ClubMember"]}>
      <OverviewDashboard
        title="Member Overview"
        description="Your club's published events and attendance."
      />
    </AuthGuard>
  );
}
