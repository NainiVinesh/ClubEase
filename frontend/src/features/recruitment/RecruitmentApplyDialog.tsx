"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { publicService } from "@/services/public.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { Club } from "@/types";

const schema = z.object({
  name: z.string().min(1, "Name is required"),
  rollNumber: z.string().min(1, "Roll number is required"),
  branch: z.string().min(1, "Branch is required"),
  year: z.coerce.number().int().min(1, "Year 1-6").max(6, "Year 1-6"),
  email: z.string().email("Enter a valid email"),
  phone: z.string().min(6, "Enter a valid phone number"),
  interestedDomain: z.string().min(1, "Tell us your area of interest"),
  whyJoin: z.string().min(10, "Please write at least 10 characters"),
});

type FormValues = z.infer<typeof schema>;

export function RecruitmentApplyDialog({ club }: { club: Club }) {
  const [open, setOpen] = useState(false);
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({ resolver: zodResolver(schema), defaultValues: { year: 1 } });

  async function onSubmit(values: FormValues) {
    try {
      await publicService.apply(club.id, values);
      toast.success(`Application submitted to ${club.name}`);
      reset();
      setOpen(false);
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger asChild>
        <Button className="w-full">Apply to join</Button>
      </DialogTrigger>
      <DialogContent className="max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>Apply to {club.name}</DialogTitle>
          <DialogDescription>
            No account needed — the club president will review your application.
          </DialogDescription>
        </DialogHeader>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Full name" error={errors.name?.message}>
              <Input {...register("name")} />
            </Field>
            <Field label="Roll number" error={errors.rollNumber?.message}>
              <Input {...register("rollNumber")} />
            </Field>
            <Field label="Branch" error={errors.branch?.message}>
              <Input {...register("branch")} />
            </Field>
            <Field label="Year" error={errors.year?.message}>
              <Input type="number" min={1} max={6} {...register("year")} />
            </Field>
            <Field label="Email" error={errors.email?.message}>
              <Input type="email" {...register("email")} />
            </Field>
            <Field label="Phone" error={errors.phone?.message}>
              <Input {...register("phone")} />
            </Field>
          </div>
          <Field label="Interested domain" error={errors.interestedDomain?.message}>
            <Input {...register("interestedDomain")} placeholder="e.g. Web Development, Design" />
          </Field>
          <Field label="Why do you want to join?" error={errors.whyJoin?.message}>
            <Textarea {...register("whyJoin")} rows={4} />
          </Field>
          <Button type="submit" disabled={isSubmitting} className="w-full">
            {isSubmitting ? "Submitting..." : "Submit application"}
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
