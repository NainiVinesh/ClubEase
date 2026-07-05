"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { CheckCircle2 } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { publicService } from "@/services/public.service";
import { getApiErrorMessage } from "@/services/apiClient";

const schema = z.object({
  name: z.string().min(1, "Name is required"),
  rollNumber: z.string().min(1, "Roll number is required"),
  branch: z.string().min(1, "Branch is required"),
  year: z.coerce.number().int().min(1, "Year 1-6").max(6, "Year 1-6"),
  email: z.string().email("Enter a valid email"),
  phone: z.string().min(6, "Enter a valid phone number"),
});

type FormValues = z.infer<typeof schema>;

export function EventRegistrationForm({ eventId }: { eventId: string }) {
  const [done, setDone] = useState(false);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({ resolver: zodResolver(schema), defaultValues: { year: 1 } });

  async function onSubmit(values: FormValues) {
    try {
      await publicService.register(eventId, values);
      toast.success("You're registered! See you there.");
      setDone(true);
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  if (done) {
    return (
      <div className="flex flex-col items-center gap-2 rounded-xl border bg-card p-8 text-center">
        <CheckCircle2 className="h-10 w-10 text-emerald-500" />
        <p className="font-semibold">Registration confirmed</p>
        <p className="text-sm text-muted-foreground">
          A confirmation has been recorded against your roll number.
        </p>
      </div>
    );
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="Full name" error={errors.name?.message}>
          <Input {...register("name")} placeholder="Jane Doe" />
        </Field>
        <Field label="Roll number" error={errors.rollNumber?.message}>
          <Input {...register("rollNumber")} placeholder="21CS101" />
        </Field>
        <Field label="Branch" error={errors.branch?.message}>
          <Input {...register("branch")} placeholder="Computer Science" />
        </Field>
        <Field label="Year" error={errors.year?.message}>
          <Input type="number" min={1} max={6} {...register("year")} />
        </Field>
        <Field label="Email" error={errors.email?.message}>
          <Input type="email" {...register("email")} placeholder="jane@college.edu" />
        </Field>
        <Field label="Phone" error={errors.phone?.message}>
          <Input {...register("phone")} placeholder="9876543210" />
        </Field>
      </div>
      <Button type="submit" disabled={isSubmitting} className="w-full">
        {isSubmitting ? "Registering..." : "Register for this event"}
      </Button>
    </form>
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
