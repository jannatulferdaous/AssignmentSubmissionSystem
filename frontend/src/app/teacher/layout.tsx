import Link from "next/link";
import { DashboardHeader } from "@/components/DashboardHeader";

export default function TeacherLayout({ children }: { children: React.ReactNode }) {
  return (
    <div className="min-h-screen">
      <DashboardHeader title="My Assignments" />
      <div className="mx-auto max-w-4xl px-4 py-6">
        <div className="mb-4 flex justify-end">
          <Link
            href="/teacher/assignments/new"
            className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700"
          >
            + New Assignment
          </Link>
        </div>
        <main>{children}</main>
      </div>
    </div>
  );
}
