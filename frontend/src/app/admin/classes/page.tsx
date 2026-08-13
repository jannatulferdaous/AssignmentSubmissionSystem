"use client";

import { useState, FormEvent } from "react";
import { useFetch } from "@/hooks/useFetch";
import { classesApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";

export default function ClassesPage() {
  const { state, refetch } = useFetch(() => classesApi.getAll());
  const [name, setName] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    if (!name.trim()) {
      setError("Class name is required.");
      return;
    }

    setIsSubmitting(true);
    try {
      await classesApi.create({ name: name.trim() });
      setName("");
      refetch();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not create the class.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-2">
      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">Create Class</h2>
        <form onSubmit={handleSubmit} className="space-y-3">
          <div>
            <label className="mb-1 block text-sm font-medium">Name</label>
            <input
              value={name}
              onChange={(e) => setName(e.target.value)}
              placeholder="e.g. Class 10"
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm"
            />
          </div>
          {error && <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</p>}
          <button
            type="submit"
            disabled={isSubmitting}
            className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
          >
            {isSubmitting ? "Creating..." : "Create Class"}
          </button>
        </form>
      </div>

      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="mb-4 font-medium">All Classes</h2>
        {state.status === "loading" && <p className="text-sm text-gray-500">Loading...</p>}
        {state.status === "error" && (
          <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{state.message}</p>
        )}
        {state.status === "success" && (
          <ul className="divide-y divide-gray-100">
            {state.data.map((c) => (
              <li key={c.id} className="py-2 text-sm">{c.name}</li>
            ))}
          </ul>
        )}
      </div>
    </div>
  );
}
