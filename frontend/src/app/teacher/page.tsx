"use client";

import Link from "next/link";
import { useFetch } from "@/hooks/useFetch";
import { assignmentsApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";
import { useState } from "react";

function formatDeadline(iso: string): string {
  return new Date(iso).toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}

export default function TeacherAssignmentsPage() {
  const { state, refetch } = useFetch(() => assignmentsApi.getAll());
  const [actionError, setActionError] = useState<string | null>(null);
  const [busyId, setBusyId] = useState<number | null>(null);

  async function togglePublish(id: number, currentStatus: string): Promise<void> {
    setActionError(null);
    setBusyId(id);
    try {
      const next = currentStatus === "Published" ? "Draft" : "Published";
      await assignmentsApi.setStatus(id, next);
      refetch();
    } catch (err) {
      setActionError(err instanceof ApiError ? err.message : "Could not update status.");
    } finally {
      setBusyId(null);
    }
  }

  async function handleDelete(id: number): Promise<void> {
    if (!confirm("Delete this assignment? This also removes any submissions for it.")) return;
    setActionError(null);
    setBusyId(id);
    try {
      await assignmentsApi.remove(id);
      refetch();
    } catch (err) {
      setActionError(err instanceof ApiError ? err.message : "Could not delete assignment.");
    } finally {
      setBusyId(null);
    }
  }

  if (state.status === "loading") return <p className="text-gray-500">Loading assignments...</p>;
  if (state.status === "error") {
    return <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{state.message}</p>;
  }

  return (
    <div className="space-y-3">
      {actionError && (
        <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{actionError}</p>
      )}

      {state.data.length === 0 && (
        <p className="text-gray-500">You haven&apos;t created any assignments yet.</p>
      )}

      {state.data.map((assignment) => (
        <div key={assignment.id} className="rounded-lg border border-gray-200 bg-white p-4 shadow-sm">
          <div className="flex items-start justify-between gap-4">
            <div>
              <h2 className="font-medium">{assignment.title}</h2>
              <p className="text-sm text-gray-500">
                {assignment.subjectName} · {assignment.className} · Max marks: {assignment.maxMarks}
              </p>
              <p className="text-sm text-gray-500">Deadline: {formatDeadline(assignment.deadline)}</p>
            </div>
            <span
              className={`shrink-0 rounded-full px-2 py-0.5 text-xs font-medium ${
                assignment.status === "Published" ? "bg-green-50 text-green-700" : "bg-gray-100 text-gray-600"
              }`}
            >
              {assignment.status}
            </span>
          </div>

          <div className="mt-3 flex flex-wrap gap-3 text-sm">
            <Link href={`/teacher/assignments/${assignment.id}/submissions`} className="font-medium text-blue-600 hover:underline">
              View Submissions
            </Link>
            <Link href={`/teacher/assignments/${assignment.id}/edit`} className="font-medium text-gray-600 hover:underline">
              Edit
            </Link>
            <button
              onClick={() => togglePublish(assignment.id, assignment.status)}
              disabled={busyId === assignment.id}
              className="font-medium text-gray-600 hover:underline disabled:opacity-50"
            >
              {assignment.status === "Published" ? "Unpublish" : "Publish"}
            </button>
            <button
              onClick={() => handleDelete(assignment.id)}
              disabled={busyId === assignment.id}
              className="font-medium text-red-600 hover:underline disabled:opacity-50"
            >
              Delete
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}
