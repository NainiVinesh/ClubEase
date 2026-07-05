"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import { ArrowRight } from "lucide-react";
import { toast } from "sonner";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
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
import { PageHeader } from "@/components/shared/PageHeader";
import { EventFormDialog } from "@/features/events/EventFormDialog";
import { eventsService } from "@/services/events.service";
import { getApiErrorMessage } from "@/services/apiClient";
import { useAuthStore } from "@/store/auth";
import type { EventItem } from "@/types";
import { formatDate } from "@/utils/format";
import { eventStatusMeta } from "@/utils/status";

export default function DashboardEventsPage() {
  const role = useAuthStore((s) => s.user?.role);
  const [events, setEvents] = useState<EventItem[]>([]);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    try {
      const result = await eventsService.list(1, 50);
      setEvents(result.items);
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const description =
    role === "ClubPresident"
      ? "Create events and track them through the approval workflow."
      : role === "FacultyCoordinator"
        ? "Review events submitted by your club president."
        : role === "Director"
          ? "Approve events and monitor institution-wide activity."
          : "Published events for your club.";

  return (
    <div className="space-y-6">
      <PageHeader
        title="Events"
        description={description}
        action={role === "ClubPresident" ? <EventFormDialog onSaved={load} /> : undefined}
      />

      {loading ? (
        <PageLoader />
      ) : events.length === 0 ? (
        <EmptyState title="No events" description="Events will appear here once created." />
      ) : (
        <Card>
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Title</TableHead>
                <TableHead>Club</TableHead>
                <TableHead>Date</TableHead>
                <TableHead>Registrations</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Manage</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {events.map((event) => {
                const meta = eventStatusMeta[event.status];
                return (
                  <TableRow key={event.id}>
                    <TableCell className="font-medium">{event.title}</TableCell>
                    <TableCell>{event.clubName}</TableCell>
                    <TableCell>{formatDate(event.startDate)}</TableCell>
                    <TableCell>
                      {event.registrationCount}/{event.maxParticipants}
                    </TableCell>
                    <TableCell>
                      <Badge variant={meta.variant}>{meta.label}</Badge>
                    </TableCell>
                    <TableCell className="text-right">
                      <Button asChild size="sm" variant="ghost">
                        <Link href={`/dashboard/events/${event.id}`}>
                          Open <ArrowRight className="h-4 w-4" />
                        </Link>
                      </Button>
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </Card>
      )}
    </div>
  );
}
