export type UserRole =
  | "Director"
  | "FacultyCoordinator"
  | "ClubPresident"
  | "ClubMember";

export type ClubStatus = "PendingApproval" | "Approved" | "Rejected";

export type EventStatus =
  | "Draft"
  | "PendingFacultyApproval"
  | "PendingDirectorApproval"
  | "Published"
  | "Completed"
  | "Rejected";

export type ApplicationStatus =
  | "Pending"
  | "Shortlisted"
  | "Accepted"
  | "Rejected";

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[] | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

export interface User {
  id: string;
  fullName: string;
  email: string;
  role: UserRole;
  clubId?: string | null;
  clubName?: string | null;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface Club {
  id: string;
  name: string;
  description: string;
  category: string;
  status: ClubStatus;
  rejectionReason?: string | null;
  facultyCoordinatorId?: string | null;
  facultyCoordinatorName?: string | null;
  presidentId?: string | null;
  presidentName?: string | null;
  memberCount: number;
  eventCount: number;
  createdAt: string;
}

export interface EventItem {
  id: string;
  title: string;
  description: string;
  category: string;
  venue: string;
  startDate: string;
  endDate: string;
  registrationDeadline: string;
  maxParticipants: number;
  posterImageUrl?: string | null;
  status: EventStatus;
  rejectionReason?: string | null;
  clubId: string;
  clubName: string;
  createdByName: string;
  registrationCount: number;
  attendanceCount: number;
  createdAt: string;
}

export interface PublicEvent {
  id: string;
  title: string;
  description: string;
  category: string;
  venue: string;
  startDate: string;
  endDate: string;
  registrationDeadline: string;
  maxParticipants: number;
  posterImageUrl?: string | null;
  clubId: string;
  clubName: string;
  registrationCount: number;
  registrationOpen: boolean;
}

export interface RecruitmentApplication {
  id: string;
  clubId: string;
  clubName: string;
  name: string;
  rollNumber: string;
  branch: string;
  year: number;
  email: string;
  phone: string;
  interestedDomain: string;
  whyJoin: string;
  status: ApplicationStatus;
  createdAt: string;
}

export interface EventRegistration {
  id: string;
  eventId: string;
  eventTitle: string;
  name: string;
  rollNumber: string;
  branch: string;
  year: number;
  email: string;
  phone: string;
  attended: boolean;
  createdAt: string;
}

export interface AttendanceRecord {
  id: string;
  eventId: string;
  eventRegistrationId: string;
  studentName: string;
  rollNumber: string;
  scannedAt: string;
  markedByName: string;
}

export interface EventQr {
  eventId: string;
  title: string;
  qrToken: string;
  qrImageDataUri: string;
}

export interface StatCard {
  label: string;
  value: number;
}

export interface ChartPoint {
  label: string;
  value: number;
}

export interface Dashboard {
  role: string;
  stats: StatCard[];
  eventsByStatus: ChartPoint[];
  registrationsByClub: ChartPoint[];
}
