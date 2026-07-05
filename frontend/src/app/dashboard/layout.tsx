import { AuthGuard } from "@/components/layout/AuthGuard";
import { DashboardSidebar } from "@/components/layout/DashboardSidebar";

export default function DashboardLayout({ children }: { children: React.ReactNode }) {
  return (
    <AuthGuard>
      <div className="flex min-h-screen bg-muted/30">
        <div className="hidden md:block">
          <DashboardSidebar />
        </div>
        <div className="flex-1 overflow-x-hidden">
          <div className="mx-auto max-w-6xl px-4 py-8 sm:px-8">{children}</div>
        </div>
      </div>
    </AuthGuard>
  );
}
