"use client";

import { useCallback, useEffect, useState } from "react";
import { Check, Trash2, X } from "lucide-react";
import { toast } from "sonner";
import { AuthGuard } from "@/components/layout/AuthGuard";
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
import { ClubFormDialog } from "@/features/clubs/ClubFormDialog";
import { clubsService } from "@/services/clubs.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { Club } from "@/types";
import { clubStatusMeta } from "@/utils/status";

function ClubsPageInner() {
  const [clubs, setClubs] = useState<Club[]>([]);
  const [loading, setLoading] = useState(true);

  const load = useCallback(async () => {
    try {
      const result = await clubsService.list(1, 50);
      setClubs(result.items);
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  async function act(fn: () => Promise<unknown>, message: string) {
    try {
      await fn();
      toast.success(message);
      load();
    } catch (error) {
      toast.error(getApiErrorMessage(error));
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title="Clubs"
        description="Approve club requests and manage the club directory."
        action={<ClubFormDialog onSaved={load} />}
      />

      {loading ? (
        <PageLoader />
      ) : clubs.length === 0 ? (
        <EmptyState title="No clubs yet" description="Create the first club to get started." />
      ) : (
        <Card>
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Category</TableHead>
                <TableHead>President</TableHead>
                <TableHead>Members</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {clubs.map((club) => {
                const meta = clubStatusMeta[club.status];
                return (
                  <TableRow key={club.id}>
                    <TableCell className="font-medium">{club.name}</TableCell>
                    <TableCell>{club.category}</TableCell>
                    <TableCell>{club.presidentName ?? "—"}</TableCell>
                    <TableCell>{club.memberCount}</TableCell>
                    <TableCell>
                      <Badge variant={meta.variant}>{meta.label}</Badge>
                    </TableCell>
                    <TableCell>
                      <div className="flex justify-end gap-2">
                        {club.status === "PendingApproval" && (
                          <>
                            <Button
                              size="sm"
                              onClick={() =>
                                act(() => clubsService.approve(club.id), "Club approved")
                              }
                            >
                              <Check className="h-4 w-4" /> Approve
                            </Button>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => {
                                const reason = window.prompt("Reason for rejection?");
                                if (reason)
                                  act(
                                    () => clubsService.reject(club.id, reason),
                                    "Club rejected"
                                  );
                              }}
                            >
                              <X className="h-4 w-4" /> Reject
                            </Button>
                          </>
                        )}
                        <Button
                          size="sm"
                          variant="ghost"
                          onClick={() => {
                            if (window.confirm(`Delete ${club.name}?`))
                              act(() => clubsService.remove(club.id), "Club deleted");
                          }}
                        >
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </div>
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

export default function ClubsPage() {
  return (
    <AuthGuard allow={["Director"]}>
      <ClubsPageInner />
    </AuthGuard>
  );
}
