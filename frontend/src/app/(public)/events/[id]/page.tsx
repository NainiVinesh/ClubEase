"use client";

import { useEffect, useState } from "react";
import { useParams } from "next/navigation";
import Link from "next/link";
import { ArrowLeft, CalendarDays, Clock, MapPin, Users } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { PageLoader } from "@/components/ui/spinner";
import { EmptyState } from "@/components/shared/EmptyState";
import { EventRegistrationForm } from "@/features/events/EventRegistrationForm";
import { publicService } from "@/services/public.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { PublicEvent } from "@/types";
import { formatDateTime } from "@/utils/format";

export default function EventDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [event, setEvent] = useState<PublicEvent | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    (async () => {
      try {
        setEvent(await publicService.event(id));
      } catch (err) {
        setError(getApiErrorMessage(err, "Event not found."));
      } finally {
        setLoading(false);
      }
    })();
  }, [id]);

  if (loading) return <PageLoader label="Loading event..." />;
  if (error || !event)
    return (
      <div className="container py-10">
        <EmptyState title="Event unavailable" description={error ?? undefined} />
      </div>
    );

  return (
    <div className="container space-y-6 py-10">
      <Button asChild variant="ghost" size="sm">
        <Link href="/events">
          <ArrowLeft className="h-4 w-4" /> Back to events
        </Link>
      </Button>

      <div className="grid gap-6 lg:grid-cols-[1.4fr_1fr]">
        <div className="space-y-4">
          {event.posterImageUrl ? (
            // eslint-disable-next-line @next/next/no-img-element
            <img src={event.posterImageUrl} alt={event.title} className="h-64 w-full rounded-xl object-cover" />
          ) : (
            <div className="flex h-64 w-full items-center justify-center rounded-xl bg-gradient-to-br from-primary/20 to-accent">
              <CalendarDays className="h-12 w-12 text-primary/70" />
            </div>
          )}
          <div className="flex flex-wrap items-center gap-2">
            <Badge variant="secondary">{event.category}</Badge>
            <Badge>{event.clubName}</Badge>
            {event.registrationOpen ? (
              <Badge variant="success">Registration open</Badge>
            ) : (
              <Badge variant="destructive">Registration closed</Badge>
            )}
          </div>
          <h1 className="text-3xl font-bold tracking-tight">{event.title}</h1>
          <p className="whitespace-pre-line text-muted-foreground">{event.description}</p>

          <div className="grid gap-3 sm:grid-cols-2">
            <Info icon={CalendarDays} label="Starts" value={formatDateTime(event.startDate)} />
            <Info icon={Clock} label="Ends" value={formatDateTime(event.endDate)} />
            <Info icon={MapPin} label="Venue" value={event.venue} />
            <Info
              icon={Users}
              label="Capacity"
              value={`${event.registrationCount}/${event.maxParticipants}`}
            />
          </div>
        </div>

        <Card className="h-fit">
          <CardHeader>
            <CardTitle>Register</CardTitle>
            <p className="text-sm text-muted-foreground">
              Registration closes {formatDateTime(event.registrationDeadline)}.
            </p>
          </CardHeader>
          <CardContent>
            {event.registrationOpen ? (
              <EventRegistrationForm eventId={event.id} />
            ) : (
              <p className="text-sm text-muted-foreground">
                Registration is closed for this event.
              </p>
            )}
          </CardContent>
        </Card>
      </div>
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
    <div className="flex items-center gap-3 rounded-lg border bg-card p-3">
      <Icon className="h-5 w-5 text-primary" />
      <div>
        <p className="text-xs text-muted-foreground">{label}</p>
        <p className="text-sm font-medium">{value}</p>
      </div>
    </div>
  );
}
