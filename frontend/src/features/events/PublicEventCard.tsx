import Link from "next/link";
import { CalendarDays, MapPin, Users } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import type { PublicEvent } from "@/types";
import { formatDate } from "@/utils/format";

export function PublicEventCard({ event }: { event: PublicEvent }) {
  return (
    <Card className="flex flex-col overflow-hidden">
      {event.posterImageUrl ? (
        // eslint-disable-next-line @next/next/no-img-element
        <img src={event.posterImageUrl} alt={event.title} className="h-40 w-full object-cover" />
      ) : (
        <div className="flex h-40 w-full items-center justify-center bg-gradient-to-br from-primary/20 to-accent">
          <CalendarDays className="h-10 w-10 text-primary/70" />
        </div>
      )}
      <CardHeader className="pb-2">
        <div className="flex items-center justify-between gap-2">
          <Badge variant="secondary">{event.category}</Badge>
          {event.registrationOpen ? (
            <Badge variant="success">Open</Badge>
          ) : (
            <Badge variant="destructive">Closed</Badge>
          )}
        </div>
        <CardTitle className="text-lg">{event.title}</CardTitle>
        <p className="text-sm text-muted-foreground">{event.clubName}</p>
      </CardHeader>
      <CardContent className="flex-1 space-y-2 text-sm text-muted-foreground">
        <p className="line-clamp-2">{event.description}</p>
        <div className="flex items-center gap-2">
          <CalendarDays className="h-4 w-4" /> {formatDate(event.startDate)}
        </div>
        <div className="flex items-center gap-2">
          <MapPin className="h-4 w-4" /> {event.venue}
        </div>
        <div className="flex items-center gap-2">
          <Users className="h-4 w-4" /> {event.registrationCount}/{event.maxParticipants} registered
        </div>
      </CardContent>
      <CardFooter>
        <Button asChild className="w-full">
          <Link href={`/events/${event.id}`}>View & Register</Link>
        </Button>
      </CardFooter>
    </Card>
  );
}
