"use client";

import { useState, FormEvent } from "react";
import { useFetch } from "@/hooks/useFetch";
import { classesApi, enrollmentsApi, usersApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";

export default function EnrollmentsPage() {
  const { state: enrollmentsState, refetch } = useFetch(() => enrollmentsApi.getAll());
  const { state: studentsState } = useFetch(() => usersApi.getAll("Student"));
  const { state: classesState } = useFetch(() => classesApi.getAll());

  const [studentId, setStudentId] = useState<number | "">("");
  const [classId, setClassId] = useState<number | "">("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    if (studentId === "" || classId === "") {
      setError("Select both a student and a class.");
      return;
    }

    setIsSubmitting(true);
    try {
      await enrollmentsApi.create({ studentId: Number(studentId), classId: Number(classId) });
      setStudentId("");
      setClassId("");
      refetch();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not create the enrollment.");
    } finally {
      setIsSubmitting(false);
    }
  }

  async function handleRemove(id: number): Promise<void> {
    if (!confirm("Remove this enrollment?")) return;
    try {
      await enrollmentsApi.remove(id);
      refetch();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not remove the enrollment.");
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">Enroll a Student</h2>
        <p className="mb-3 text-xs text-gray-500">
          A student can be enrolled in more than one class — submit this form again for each additional class.
        </p>
        <form onSubmit={handleSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm font-medium">Student</label>
            <select
              value={studentId}
              onChange={(e) => setStudentId(e.target.value ? Number(e.target.value) : "")}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            >
              <option value="">Select a student...</option>
              {studentsState.status === "success" &&
                studentsState.data.map((s) => (
                  <option key={s.id} value={s.id}>{s.fullName} ({s.email})</option>
                ))}
            </select>
          </div>
          <div>
            <label className="mb-1 block text-sm font-medium">Class</label>
            <select
              value={classId}
              onChange={(e) => setClassId(e.target.value ? Number(e.target.value) : "")}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            >
              <option value="">Select a class...</option>
              {classesState.status === "success" &&
                classesState.data.map((c) => (
                  <option key={c.id} value={c.id}>{c.name}</option>
                ))}
            </select>
          </div>
          {error && <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</p>}
          <button
            type="submit"
            disabled={isSubmitting}
            className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
          >
            {isSubmitting ? "Enrolling..." : "Enroll Student"}
          </button>
        </form>
      </div>

      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">All Enrollments</h2>
        {enrollmentsState.status === "loading" && <p className="text-sm text-gray-500">Loading...</p>}
        {enrollmentsState.status === "error" && (
          <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{enrollmentsState.message}</p>
        )}
        {enrollmentsState.status === "success" && (
          <ul className="divide-y divide-gray-100">
            {enrollmentsState.data.map((e) => (
              <li key={e.id} className="flex items-center justify-between py-2 text-sm">
                <span>{e.studentName} <span className="text-gray-400">→ {e.className}</span></span>
                <button onClick={() => handleRemove(e.id)} className="text-xs font-medium text-red-600 hover:underline">
                  Remove
                </button>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
