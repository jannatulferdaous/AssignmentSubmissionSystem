"use client";

import { useState, FormEvent } from "react";
import { useFetch } from "@/hooks/useFetch";
import { subjectsApi, teacherAssignmentsApi, usersApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";

export default function TeacherAssignmentsPage() {
  const { state: assignmentsState, refetch } = useFetch(() => teacherAssignmentsApi.getAll());
  const { state: teachersState } = useFetch(() => usersApi.getAll("Teacher"));
  const { state: subjectsState } = useFetch(() => subjectsApi.getAll());

  const [teacherId, setTeacherId] = useState<number | "">("");
  const [subjectId, setSubjectId] = useState<number | "">("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    if (teacherId === "" || subjectId === "") {
      setError("Select both a teacher and a subject.");
      return;
    }

    setIsSubmitting(true);
    try {
      await teacherAssignmentsApi.create({ teacherId: Number(teacherId), subjectId: Number(subjectId) });
      setTeacherId("");
      setSubjectId("");
      refetch();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not create the assignment.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">Assign a Teacher to a Subject</h2>
        <form onSubmit={handleSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm font-medium">Teacher</label>
            <select
              value={teacherId}
              onChange={(e) => setTeacherId(e.target.value ? Number(e.target.value) : "")}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            >
              <option value="">Select a teacher...</option>
              {teachersState.status === "success" &&
                teachersState.data.map((t) => (
                  <option key={t.id} value={t.id}>{t.fullName} ({t.email})</option>
                ))}
            </select>
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium">Subject</label>
            <select
              value={subjectId}
              onChange={(e) => setSubjectId(e.target.value ? Number(e.target.value) : "")}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            >
              <option value="">Select a subject...</option>
              {subjectsState.status === "success" &&
                subjectsState.data.map((s) => (
                  <option key={s.id} value={s.id}>{s.name} ({s.className})</option>
                ))}
            </select>
          </div>
          {error && <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</p>}
          <button
            type="submit"
            disabled={isSubmitting}
            className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
          >
            {isSubmitting ? "Assigning..." : "Assign"}
          </button>
        </form>
      </div>

      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">All Teacher Assignments</h2>
        {assignmentsState.status === "loading" && <p className="text-sm text-gray-500">Loading...</p>}
        {assignmentsState.status === "error" && (
          <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{assignmentsState.message}</p>
        )}
        {assignmentsState.status === "success" && (
          <ul className="divide-y divide-gray-100">
            {assignmentsState.data.map((ta) => (
              <li key={ta.id} className="py-2 text-sm">
                {ta.teacherName} <span className="text-gray-400">→ {ta.subjectName} ({ta.className})</span>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
