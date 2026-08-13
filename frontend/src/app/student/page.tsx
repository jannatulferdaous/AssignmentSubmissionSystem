"use client";

import Link from "next/link";
import { useFetch } from "@/hooks/useFetch";
import { assignmentsApi } from "@/lib/resources";

function formatDeadline(iso: string): string {
  return new Date(iso).toLocaleString(undefined, {
    dateStyle: "medium",
    timeStyle: "short"
  });
}

function isPastDeadline(iso: string): boolean {
  return new Date(iso).getTime() < Date.now();
}

export default function StudentAssignmentsPage() {
  const { state } = useFetch(() => assignmentsApi.getAll());

  if (state.status === "loading") {
    return <p className="text-gray-500">Loading assignments...</p>;
  }

  if (state.status === "error") {
    return <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{state.message}</p>;
  }

  if (state.data.length === 0) {
    return <p className="text-gray-500">No assignments have been published for your classes yet.</p>;
  }

  return (
    <div className="space-y-3">
      {state.data.map((assignment) => (
        <Link
          key={assignment.id}
          href={`/student/assignments/${assignment.id}`}
          className="block rounded-lg border border-gray-200 bg-white p-4 shadow-sm hover:border-blue-300"
        >
          <div className="flex items-start justify-between gap-4">
            <div>
              <h2 className="font-medium">{assignment.title}</h2>
              <p className="text-sm text-gray-500">
                {assignment.subjectName} · {assignment.className}
              </p>
            </div>
            <span
              className={`shrink-0 rounded-full px-2 py-0.5 text-xs font-medium ${
                isPastDeadline(assignment.deadline)
                  ? "bg-red-50 text-red-700"
                  : "bg-green-50 text-green-700"
              }`}
            >
              {isPastDeadline(assignment.deadline) ? "Deadline passed" : "Open"}
            </span>
          </div>
          <p className="mt-2 text-sm text-gray-500">
            Deadline: {formatDeadline(assignment.deadline)} · Max marks: {assignment.maxMarks}
          </p>
        </Link>
      ))}
    </div>
  );
}
