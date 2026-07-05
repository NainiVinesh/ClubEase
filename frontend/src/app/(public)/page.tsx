import Link from "next/link";
import { CalendarDays, QrCode, ShieldCheck, Users } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";

const features = [
  {
    icon: CalendarDays,
    title: "Event Approvals",
    description: "A clear Draft → Faculty → Director → Published workflow keeps every event accountable.",
  },
  {
    icon: Users,
    title: "Recruitment",
    description: "Students apply to clubs in seconds; presidents shortlist and accept with one click.",
  },
  {
    icon: QrCode,
    title: "QR Attendance",
    description: "Every published event gets a QR code so members can check students in on the spot.",
  },
  {
    icon: ShieldCheck,
    title: "Role-based Access",
    description: "Director, Faculty, President and Member each get a tailored, secure dashboard.",
  },
];

export default function HomePage() {
  return (
    <div>
      <section className="border-b bg-gradient-to-b from-accent/60 to-background">
        <div className="container flex flex-col items-center gap-6 py-20 text-center">
          <span className="rounded-full border bg-card px-4 py-1 text-sm text-muted-foreground">
            The college club operating system
          </span>
          <h1 className="max-w-3xl text-4xl font-bold tracking-tight sm:text-5xl">
            Run your college clubs, events and recruitment in one place.
          </h1>
          <p className="max-w-2xl text-lg text-muted-foreground">
            ClubEase streamlines event approvals, student recruitment, registrations and
            attendance — so your club spends time on what matters.
          </p>
          <div className="flex flex-wrap items-center justify-center gap-3">
            <Button asChild size="lg">
              <Link href="/events">Browse Events</Link>
            </Button>
            <Button asChild size="lg" variant="outline">
              <Link href="/recruitment">Join a Club</Link>
            </Button>
          </div>
        </div>
      </section>

      <section className="container py-16">
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-4">
          {features.map((f) => (
            <Card key={f.title}>
              <CardContent className="flex flex-col gap-3 p-6">
                <div className="flex h-11 w-11 items-center justify-center rounded-lg bg-primary/10 text-primary">
                  <f.icon className="h-6 w-6" />
                </div>
                <h3 className="font-semibold">{f.title}</h3>
                <p className="text-sm text-muted-foreground">{f.description}</p>
              </CardContent>
            </Card>
          ))}
        </div>
      </section>
    </div>
  );
}
