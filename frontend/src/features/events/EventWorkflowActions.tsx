"use client";

import { Check, Send, Trash2, X, Flag } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import { EventFormDialog } from "@/features/events/EventFormDialog";
import { eventsService, type EventTransition } from "@/services/events.service";
import { getApiErrorMessage } from "@/services/apiClient";
import { useAuthStore } from "@/store/auth";
import type { EventItem } from "@/types";

export function EventWorkflowActions({
  event,
  onChanged,
}: {
  event: EventItem;
  onChanged: () => void;
}) {
  const role = useAuthStore((s) => s.user?.role);

  async function transition(action: EventTransition, message: string, reason?: string) {
    try {
      await eventsService.transition(event.id, action, reason);
      toast.success(message);
      onChanged();
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  function reject(action: EventTransition) {
    const reason = window.prompt("Reason for rejection?");
    if (reason) transition(action, "Event rejected", reason);
  }

  async function remove() {
    if (!window.confirm("Delete this event?")) return;
    try {
      await eventsService.remove(event.id);
      toast.success("Event deleted");
      window.location.href = "/dashboard/events";
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  const isPresident = role === "ClubPresident";
  const isFaculty = role === "FacultyCoordinator";
  const isDirector = role === "Director";
  const editable = isPresident && (event.status === "Draft" || event.status === "Rejected");

  return (
    <div className="flex flex-wrap gap-2">
      {editable && <EventFormDialog event={event} onSaved={onChanged} />}

      {isPresident && (event.status === "Draft" || event.status === "Rejected") && (
        <Button size="sm" onClick={() => transition("submit", "Submitted for faculty approval")}>
          <Send className="h-4 w-4" /> Submit for approval
        </Button>
      )}

      {isFaculty && event.status === "PendingFacultyApproval" && (
        <>
          <Button size="sm" onClick={() => transition("faculty-approve", "Forwarded to director")}>
            <Check className="h-4 w-4" /> Approve
          </Button>
          <Button size="sm" variant="outline" onClick={() => reject("faculty-reject")}>
            <X className="h-4 w-4" /> Reject
          </Button>
        </>
      )}

      {isDirector && event.status === "PendingDirectorApproval" && (
        <>
          <Button size="sm" onClick={() => transition("director-approve", "Event published")}>
            <Check className="h-4 w-4" /> Approve & publish
          </Button>
          <Button size="sm" variant="outline" onClick={() => reject("director-reject")}>
            <X className="h-4 w-4" /> Reject
          </Button>
        </>
      )}

      {(isDirector || isPresident) && event.status === "Published" && (
        <Button size="sm" variant="secondary" onClick={() => transition("complete", "Event completed")}>
          <Flag className="h-4 w-4" /> Mark completed
        </Button>
      )}

      {editable && (
        <Button size="sm" variant="ghost" onClick={remove}>
          <Trash2 className="h-4 w-4" /> Delete
        </Button>
      )}
    </div>
  );
}
