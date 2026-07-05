export function Footer() {
  return (
    <footer className="border-t bg-card">
      <div className="container flex flex-col items-center justify-between gap-2 py-6 text-sm text-muted-foreground md:flex-row">
        <p>© {new Date().getFullYear()} ClubEase. Built for college clubs.</p>
        <p>Events · Recruitment · Attendance</p>
      </div>
    </footer>
  );
}
