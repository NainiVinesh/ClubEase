import type { ApplicationStatus, ClubStatus, EventStatus, UserRole } from "@/types";

type BadgeVariant = "default" | "secondary" | "success" | "warning" | "destructive" | "outline";

export const eventStatusMeta: Record<EventStatus, { label: string; variant: BadgeVariant }> = {
  Draft: { label: "Draft", variant: "secondary" },
  PendingFacultyApproval: { label: "Pending Faculty", variant: "warning" },
  PendingDirectorApproval: { label: "Pending Director", variant: "warning" },
  Published: { label: "Published", variant: "success" },
  Completed: { label: "Completed", variant: "default" },
  Rejected: { label: "Rejected", variant: "destructive" },
};

export const clubStatusMeta: Record<ClubStatus, { label: string; variant: BadgeVariant }> = {
  PendingApproval: { label: "Pending Approval", variant: "warning" },
  Approved: { label: "Approved", variant: "success" },
  Rejected: { label: "Rejected", variant: "destructive" },
};

export const applicationStatusMeta: Record<ApplicationStatus, { label: string; variant: BadgeVariant }> = {
  Pending: { label: "Pending", variant: "secondary" },
  Shortlisted: { label: "Shortlisted", variant: "warning" },
  Accepted: { label: "Accepted", variant: "success" },
  Rejected: { label: "Rejected", variant: "destructive" },
};

export const roleLabel: Record<UserRole, string> = {
  Director: "Director of Student Affairs",
  FacultyCoordinator: "Faculty Coordinator",
  ClubPresident: "Club President",
  ClubMember: "Club Member",
};

export function dashboardPath(role: UserRole): string {
  switch (role) {
    case "Director":
      return "/dashboard/director";
    case "FacultyCoordinator":
      return "/dashboard/faculty";
    case "ClubPresident":
      return "/dashboard/president";
    case "ClubMember":
      return "/dashboard/member";
  }
}
