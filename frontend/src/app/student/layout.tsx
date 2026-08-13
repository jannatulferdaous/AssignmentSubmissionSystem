import { DashboardHeader } from "@/components/DashboardHeader";

export default function StudentLayout({ children }: { children: React.ReactNode }) {
  return (
    <div className="min-h-screen">
      <DashboardHeader title="My Assignments" />
      <main className="mx-auto max-w-4xl px-4 py-6">{children}</main>
    </div>
  );
}
