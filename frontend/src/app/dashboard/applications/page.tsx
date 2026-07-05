"use client";

import { useCallback, useEffect, useState } from "react";
import { toast } from "sonner";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { Badge } from "@/components/ui/badge";
import { Card } from "@/components/ui/card";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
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
import { recruitmentService } from "@/services/recruitment.service";
import { getApiErrorMessage } from "@/services/apiClient";
import { useAuthStore } from "@/store/auth";
import type { ApplicationStatus, RecruitmentApplication } from "@/types";
import { applicationStatusMeta } from "@/utils/status";

const statuses: ApplicationStatus[] = ["Pending", "Shortlisted", "Accepted", "Rejected"];

function ApplicationsInner() {
  const clubId = useAuthStore((s) => s.user?.clubId);
  const [apps, setApps] = useState<RecruitmentApplication[]>([]);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    if (!clubId) {
      setLoading(false);
      return;
    }
    try {
      const result = await recruitmentService.listForClub(clubId, 1, 100);
      setApps(result.items);
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }, [clubId]);

  useEffect(() => {
    load();
  }, [load]);

  async function updateStatus(id: string, status: ApplicationStatus) {
    try {
      await recruitmentService.updateStatus(id, status);
      toast.success("Application updated");
      setApps((prev) => prev.map((a) => (a.id === id ? { ...a, status } : a)));
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Recruitment Applications"
        description="Review student applications to your club and update their status."
      />

      {loading ? (
        <PageLoader />
      ) : !clubId ? (
        <EmptyState title="No club assigned" description="You are not linked to a club yet." />
      ) : apps.length === 0 ? (
        <EmptyState title="No applications yet" description="Applications will appear here." />
      ) : (
        <Card>
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Roll No</TableHead>
                <TableHead>Domain</TableHead>
                <TableHead>Contact</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="w-40">Update</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {apps.map((app) => {
                const meta = applicationStatusMeta[app.status];
                return (
                  <TableRow key={app.id}>
                    <TableCell className="font-medium">{app.name}</TableCell>
                    <TableCell>{app.rollNumber}</TableCell>
                    <TableCell>{app.interestedDomain}</TableCell>
                    <TableCell className="text-sm text-muted-foreground">{app.email}</TableCell>
                    <TableCell>
                      <Badge variant={meta.variant}>{meta.label}</Badge>
                    </TableCell>
                    <TableCell>
                      <Select
                        value={app.status}
                        onValueChange={(v) => updateStatus(app.id, v as ApplicationStatus)}
                      >
                        <SelectTrigger>
                          <SelectValue />
                        </SelectTrigger>
                        <SelectContent>
                          {statuses.map((s) => (
                            <SelectItem key={s} value={s}>
                              {applicationStatusMeta[s].label}
                            </SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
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

export default function ApplicationsPage() {
  return (
    <AuthGuard allow={["ClubPresident"]}>
      <ApplicationsInner />
    </AuthGuard>
  );
}
