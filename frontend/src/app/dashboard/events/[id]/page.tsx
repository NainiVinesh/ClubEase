"use client";

import { useCallback, useEffect, useState } from "react";
import { useParams } from "next/navigation";
import Link from "next/link";
import { ArrowLeft, CalendarDays, MapPin, Users } from "lucide-react";
import { toast } from "sonner";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { PageLoader } from "@/components/ui/spinner";
import { EmptyState } from "@/components/shared/EmptyState";
import { EventWorkflowActions } from "@/features/events/EventWorkflowActions";
import { eventsService } from "@/services/events.service";
import { registrationsService } from "@/services/registrations.service";
import { attendanceService } from "@/services/attendance.service";
import { getApiErrorMessage } from "@/services/apiClient";
import { useAuthStore } from "@/store/auth";
import type { AttendanceRecord, EventItem, EventQr, EventRegistration } from "@/types";
import { formatDateTime } from "@/utils/format";
import { eventStatusMeta } from "@/utils/status";

export default function DashboardEventDetailPage() {
  const { id } = useParams<{ id: string }>();
  const role = useAuthStore((s) => s.user?.role);
  const isStaff = role === "Director" || role === "FacultyCoordinator" || role === "ClubPresident";

  const [event, setEvent] = useState<EventItem | null>(null);
  const [registrations, setRegistrations] = useState<EventRegistration[]>([]);
  const [attendance, setAttendance] = useState<AttendanceRecord[]>([]);
  const [qr, setQr] = useState<EventQr | null>(null);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    try {
      const ev = await eventsService.get(id);
      setEvent(ev);

      const published = ev.status === "Published" || ev.status === "Completed";
      if (isStaff) {
        const regs = await registrationsService.listForEvent(id, 1, 100);
        setRegistrations(regs.items);
      }
      if (published) {
        const att = await attendanceService.listForEvent(id, 1, 100);
        setAttendance(att.items);
        try {
          setQr(await eventsService.qr(id));
        } catch {
          setQr(null);
        }
      }
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }, [id, isStaff]);

  useEffect(() => {
    load();
  }, [load]);

  if (loading) return <PageLoader label="Loading event..." />;
  if (!event)
    return <EmptyState title="Event not found" description="It may have been removed." />;

  const meta = eventStatusMeta[event.status];

  return (
    <div className="space-y-6">
      <Button asChild variant="ghost" size="sm">
        <Link href="/dashboard/events">
          <ArrowLeft className="h-4 w-4" /> Back to events
        </Link>
      </Button>

      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
        <div className="space-y-2">
          <div className="flex items-center gap-2">
            <Badge variant={meta.variant}>{meta.label}</Badge>
            <Badge variant="secondary">{event.category}</Badge>
          </div>
          <h1 className="text-2xl font-bold tracking-tight">{event.title}</h1>
          <p className="text-sm text-muted-foreground">{event.clubName}</p>
        </div>
        <EventWorkflowActions event={event} onChanged={load} />
      </div>

      {event.status === "Rejected" && event.rejectionReason && (
        <Card className="border-destructive/40 bg-destructive/5">
          <CardContent className="p-4 text-sm">
            <span className="font-medium text-destructive">Rejected: </span>
            {event.rejectionReason}
          </CardContent>
        </Card>
      )}

      <div className="grid gap-4 sm:grid-cols-3">
        <Info icon={CalendarDays} label="Starts" value={formatDateTime(event.startDate)} />
        <Info icon={MapPin} label="Venue" value={event.venue} />
        <Info
          icon={Users}
          label="Registrations"
          value={`${event.registrationCount}/${event.maxParticipants}`}
        />
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="text-base">Description</CardTitle>
        </CardHeader>
        <CardContent className="whitespace-pre-line text-sm text-muted-foreground">
          {event.description}
        </CardContent>
      </Card>

      {qr && (
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Attendance QR</CardTitle>
          </CardHeader>
          <CardContent className="flex flex-col items-center gap-3 sm:flex-row sm:items-start">
            {/* eslint-disable-next-line @next/next/no-img-element */}
            <img src={qr.qrImageDataUri} alt="Event QR" className="h-44 w-44 rounded-lg border" />
            <div className="space-y-1 text-sm">
              <p className="font-medium">Scan to check in</p>
              <p className="text-muted-foreground">
                Members enter this token on the check-in page to mark attendance.
              </p>
              <code className="mt-2 block break-all rounded bg-muted px-2 py-1 text-xs">
                {qr.qrToken}
              </code>
            </div>
          </CardContent>
        </Card>
      )}

      {isStaff && (
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Registrations ({registrations.length})</CardTitle>
          </CardHeader>
          <CardContent className="p-0">
            {registrations.length === 0 ? (
              <div className="p-6">
                <EmptyState title="No registrations yet" />
              </div>
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Name</TableHead>
                    <TableHead>Roll No</TableHead>
                    <TableHead>Branch</TableHead>
                    <TableHead>Email</TableHead>
                    <TableHead>Attended</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {registrations.map((r) => (
                    <TableRow key={r.id}>
                      <TableCell className="font-medium">{r.name}</TableCell>
                      <TableCell>{r.rollNumber}</TableCell>
                      <TableCell>{r.branch}</TableCell>
                      <TableCell>{r.email}</TableCell>
                      <TableCell>
                        {r.attended ? (
                          <Badge variant="success">Present</Badge>
                        ) : (
                          <Badge variant="secondary">—</Badge>
                        )}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </CardContent>
        </Card>
      )}

      {(event.status === "Published" || event.status === "Completed") && (
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Attendance ({attendance.length})</CardTitle>
          </CardHeader>
          <CardContent className="p-0">
            {attendance.length === 0 ? (
              <div className="p-6">
                <EmptyState title="No check-ins yet" />
              </div>
            ) : (
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Student</TableHead>
                    <TableHead>Roll No</TableHead>
                    <TableHead>Checked in</TableHead>
                    <TableHead>Marked by</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {attendance.map((a) => (
                    <TableRow key={a.id}>
                      <TableCell className="font-medium">{a.studentName}</TableCell>
                      <TableCell>{a.rollNumber}</TableCell>
                      <TableCell>{formatDateTime(a.scannedAt)}</TableCell>
                      <TableCell>{a.markedByName}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            )}
          </CardContent>
        </Card>
      )}
    </div>
  );
}

function Info({
  icon: Icon,
  label,
  value,
}: {
  icon: React.ComponentType<{ className?: string }>;
  label: string;
  value: string;
}) {
  return (
    <div className="flex items-center gap-3 rounded-lg border bg-card p-4">
      <Icon className="h-5 w-5 text-primary" />
      <div>
        <p className="text-xs text-muted-foreground">{label}</p>
        <p className="text-sm font-medium">{value}</p>
      </div>
    </div>
  );
}
