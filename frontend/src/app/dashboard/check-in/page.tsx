"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { CheckCircle2, QrCode } from "lucide-react";
import { toast } from "sonner";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { PageHeader } from "@/components/shared/PageHeader";
import { attendanceService } from "@/services/attendance.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { AttendanceRecord } from "@/types";
import { formatDateTime } from "@/utils/format";

const schema = z.object({
  qrToken: z.string().min(1, "QR token is required"),
  rollNumber: z.string().min(1, "Roll number is required"),
});

type FormValues = z.infer<typeof schema>;

function CheckInInner() {
  const [recent, setRecent] = useState<AttendanceRecord[]>([]);
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({ resolver: zodResolver(schema) });

  async function onSubmit(values: FormValues) {
    try {
      const record = await attendanceService.checkIn(values.qrToken, values.rollNumber);
      toast.success(`${record.studentName} checked in`);
      setRecent((prev) => [record, ...prev]);
      reset({ qrToken: values.qrToken, rollNumber: "" });
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="QR Check-in"
        description="Enter the event QR token and a student's roll number to mark attendance."
      />

      <div className="grid gap-6 lg:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2 text-base">
              <QrCode className="h-5 w-5 text-primary" /> Check in a student
            </CardTitle>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
              <div className="space-y-1.5">
                <Label>Event QR token</Label>
                <Input {...register("qrToken")} placeholder="Paste the QR token" />
                {errors.qrToken && (
                  <p className="text-xs text-destructive">{errors.qrToken.message}</p>
                )}
              </div>
              <div className="space-y-1.5">
                <Label>Student roll number</Label>
                <Input {...register("rollNumber")} placeholder="21CS101" />
                {errors.rollNumber && (
                  <p className="text-xs text-destructive">{errors.rollNumber.message}</p>
                )}
              </div>
              <Button type="submit" disabled={isSubmitting} className="w-full">
                {isSubmitting ? "Checking in..." : "Mark attendance"}
              </Button>
            </form>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-base">This session</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {recent.length === 0 ? (
              <p className="text-sm text-muted-foreground">No check-ins yet this session.</p>
            ) : (
              recent.map((r) => (
                <div
                  key={r.id}
                  className="flex items-center gap-3 rounded-lg border bg-card p-3 text-sm"
                >
                  <CheckCircle2 className="h-5 w-5 text-emerald-500" />
                  <div>
                    <p className="font-medium">
                      {r.studentName} · {r.rollNumber}
                    </p>
                    <p className="text-xs text-muted-foreground">
                      {formatDateTime(r.scannedAt)}
                    </p>
                  </div>
                </div>
              ))
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}

export default function CheckInPage() {
  return (
    <AuthGuard allow={["ClubMember", "ClubPresident"]}>
      <CheckInInner />
    </AuthGuard>
  );
}
