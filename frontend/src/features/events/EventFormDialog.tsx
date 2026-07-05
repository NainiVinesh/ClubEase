"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Pencil, Plus } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { eventsService } from "@/services/events.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { EventItem } from "@/types";
import { toDateTimeLocal } from "@/utils/format";

const schema = z
  .object({
    title: z.string().min(3, "Title is required"),
    category: z.string().min(2, "Category is required"),
    description: z.string().min(10, "Add a short description"),
    venue: z.string().min(2, "Venue is required"),
    startDate: z.string().min(1, "Start date is required"),
    endDate: z.string().min(1, "End date is required"),
    registrationDeadline: z.string().min(1, "Deadline is required"),
    maxParticipants: z.coerce.number().int().min(1, "Must allow at least 1"),
  })
  .refine((v) => new Date(v.endDate) >= new Date(v.startDate), {
    message: "End must be after start",
    path: ["endDate"],
  })
  .refine((v) => new Date(v.registrationDeadline) <= new Date(v.startDate), {
    message: "Deadline must be on or before start",
    path: ["registrationDeadline"],
  });

type FormValues = z.infer<typeof schema>;

export function EventFormDialog({
  event,
  onSaved,
}: {
  event?: EventItem;
  onSaved: () => void;
}) {
  const [open, setOpen] = useState(false);
  const isEdit = Boolean(event);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: event
      ? {
          title: event.title,
          category: event.category,
          description: event.description,
          venue: event.venue,
          startDate: toDateTimeLocal(event.startDate),
          endDate: toDateTimeLocal(event.endDate),
          registrationDeadline: toDateTimeLocal(event.registrationDeadline),
          maxParticipants: event.maxParticipants,
        }
      : { maxParticipants: 50 },
  });

  async function onSubmit(values: FormValues) {
    const payload = {
      ...values,
      startDate: new Date(values.startDate).toISOString(),
      endDate: new Date(values.endDate).toISOString(),
      registrationDeadline: new Date(values.registrationDeadline).toISOString(),
    };
    try {
      if (event) await eventsService.update(event.id, payload);
      else await eventsService.create(payload);
      toast.success(isEdit ? "Event updated" : "Event created as draft");
      setOpen(false);
      onSaved();
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <Button
        variant={isEdit ? "outline" : "default"}
        size={isEdit ? "sm" : "default"}
        onClick={() => setOpen(true)}
      >
        {isEdit ? (
          <>
            <Pencil className="h-4 w-4" /> Edit
          </>
        ) : (
          <>
            <Plus className="h-4 w-4" /> New Event
          </>
        )}
      </Button>
      <DialogContent className="max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{isEdit ? "Edit event" : "Create event"}</DialogTitle>
        </DialogHeader>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <Field label="Title" error={errors.title?.message}>
            <Input {...register("title")} />
          </Field>
          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Category" error={errors.category?.message}>
              <Input {...register("category")} />
            </Field>
            <Field label="Venue" error={errors.venue?.message}>
              <Input {...register("venue")} />
            </Field>
          </div>
          <Field label="Description" error={errors.description?.message}>
            <Textarea {...register("description")} rows={3} />
          </Field>
          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Start" error={errors.startDate?.message}>
              <Input type="datetime-local" {...register("startDate")} />
            </Field>
            <Field label="End" error={errors.endDate?.message}>
              <Input type="datetime-local" {...register("endDate")} />
            </Field>
            <Field label="Registration deadline" error={errors.registrationDeadline?.message}>
              <Input type="datetime-local" {...register("registrationDeadline")} />
            </Field>
            <Field label="Max participants" error={errors.maxParticipants?.message}>
              <Input type="number" min={1} {...register("maxParticipants")} />
            </Field>
          </div>
          <Button type="submit" disabled={isSubmitting} className="w-full">
            {isSubmitting ? "Saving..." : isEdit ? "Save changes" : "Create event"}
          </Button>
        </form>
      </DialogContent>
    </Dialog>
  );
}

function Field({
  label,
  error,
  children,
}: {
  label: string;
  error?: string;
  children: React.ReactNode;
}) {
  return (
    <div className="space-y-1.5">
      <Label>{label}</Label>
      {children}
      {error && <p className="text-xs text-destructive">{error}</p>}
    </div>
  );
}
