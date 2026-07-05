"use client";

import { useEffect, useState } from "react";
import { Users } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { PageLoader } from "@/components/ui/spinner";
import { EmptyState } from "@/components/shared/EmptyState";
import { PageHeader } from "@/components/shared/PageHeader";
import { RecruitmentApplyDialog } from "@/features/recruitment/RecruitmentApplyDialog";
import { publicService } from "@/services/public.service";
import { getApiErrorMessage } from "@/services/apiClient";
import type { Club } from "@/types";
import { toast } from "sonner";

export default function RecruitmentPage() {
  const [clubs, setClubs] = useState<Club[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    (async () => {
      try {
        setClubs(await publicService.clubs());
      } catch (error) {
        toast.error(getApiErrorMessage(error));
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  return (
    <div className="container space-y-6 py-10">
      <PageHeader
        title="Club Recruitment"
        description="Find a club that fits you and apply — no account required."
      />

      {loading ? (
        <PageLoader label="Loading clubs..." />
      ) : clubs.length === 0 ? (
        <EmptyState title="No clubs recruiting" description="Check back later for open recruitment." />
      ) : (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {clubs.map((club) => (
            <Card key={club.id} className="flex flex-col">
              <CardHeader>
                <Badge variant="secondary" className="w-fit">
                  {club.category}
                </Badge>
                <CardTitle className="text-lg">{club.name}</CardTitle>
              </CardHeader>
              <CardContent className="flex-1 space-y-2 text-sm text-muted-foreground">
                <p className="line-clamp-3">{club.description}</p>
                <div className="flex items-center gap-2">
                  <Users className="h-4 w-4" /> {club.memberCount} members
                </div>
              </CardContent>
              <CardFooter>
                <RecruitmentApplyDialog club={club} />
              </CardFooter>
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}
