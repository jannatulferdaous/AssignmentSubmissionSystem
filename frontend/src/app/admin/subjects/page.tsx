"use client";

import { useState, FormEvent } from "react";
import { useFetch } from "@/hooks/useFetch";
import { classesApi, subjectsApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";

export default function SubjectsPage() {
  const { state: subjectsState, refetch } = useFetch(() => subjectsApi.getAll());
  const { state: classesState } = useFetch(() => classesApi.getAll());

  const [name, setName] = useState("");
  const [classId, setClassId] = useState<number | "">("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    if (!name.trim() || classId === "") {
      setError("Subject name and class are required.");
      return;
    }

    setIsSubmitting(true);
    try {
      await subjectsApi.create({ name: name.trim(), classId: Number(classId) });
      setName("");
      setClassId("");
      refetch();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not create the subject.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">Create Subject</h2>
        <form onSubmit={handleSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm font-medium">Name</label>
            <input
              value={name}
              onChange={(e) => setName(e.target.value)}
              placeholder="e.g. Mathematics"
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            />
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
            {isSubmitting ? "Creating..." : "Create Subject"}
          </button>
        </form>
      </div>

      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">All Subjects</h2>
        {subjectsState.status === "loading" && <p className="text-sm text-gray-500">Loading...</p>}
        {subjectsState.status === "error" && (
          <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{subjectsState.message}</p>
        )}
        {subjectsState.status === "success" && (
          <ul className="divide-y divide-gray-100">
            {subjectsState.data.map((s) => (
              <li key={s.id} className="py-2 text-sm">
                {s.name} <span className="text-gray-400">({s.className})</span>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
