"use client";

import { useEffect, useState } from "react";
import { Search } from "lucide-react";
import { Input } from "@/components/ui/input";
import { PageLoader } from "@/components/ui/spinner";
import { EmptyState } from "@/components/shared/EmptyState";
import { PageHeader } from "@/components/shared/PageHeader";
import { PublicEventCard } from "@/features/events/PublicEventCard";
import { publicService } from "@/services/public.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { PublicEvent } from "@/types";
import { toast } from "sonner";

export default function EventsPage() {
  const [events, setEvents] = useState<PublicEvent[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");

  useEffect(() => {
    const timer = setTimeout(async () => {
      setLoading(true);
      try {
        const result = await publicService.events(1, 12, search || undefined);
        setEvents(result.items);
      } catch (error) {
        toast.error(getApiErrorMessage(error));
      } finally {
        setLoading(false);
      }
    }, 250);
    return () => clearTimeout(timer);
  }, [search]);

  return (
    <div className="container space-y-6 py-10">
      <PageHeader
        title="Upcoming Events"
        description="Discover events across all clubs and register in seconds — no login required."
      />

      <div className="relative max-w-md">
        <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
        <Input
          placeholder="Search events by title or category"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="pl-9"
        />
      </div>

      {loading ? (
        <PageLoader label="Loading events..." />
      ) : events.length === 0 ? (
        <EmptyState title="No events found" description="Check back soon for upcoming events." />
      ) : (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {events.map((event) => (
            <PublicEventCard key={event.id} event={event} />
          ))}
        </div>
      )}
    </div>
  );
}
