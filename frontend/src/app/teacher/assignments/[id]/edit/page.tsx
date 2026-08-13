"use client";

import { useState, useEffect, FormEvent } from "react";
import { useParams, useRouter } from "next/navigation";
import { useFetch } from "@/hooks/useFetch";
import { assignmentsApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";

function toDatetimeLocalValue(iso: string): string {
  const date = new Date(iso);
  const offset = date.getTimezoneOffset();
  const local = new Date(date.getTime() - offset * 60 * 1000);
  return local.toISOString().slice(0, 16);
}

export default function EditAssignmentPage() {
  const params = useParams<{ id: string }>();
  const assignmentId = Number(params.id);
  const router = useRouter();

  const { state } = useFetch(() => assignmentsApi.getById(assignmentId), [assignmentId]);

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [deadline, setDeadline] = useState("");
  const [maxMarks, setMaxMarks] = useState(100);
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Pre-fill the form once the assignment loads.
  useEffect(() => {
    if (state.status === "success") {
      setTitle(state.data.title);
      setDescription(state.data.description);
      setDeadline(toDatetimeLocalValue(state.data.deadline));
      setMaxMarks(state.data.maxMarks);
    }
  }, [state]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    if (!title.trim() || !description.trim() || !deadline || maxMarks <= 0) {
      setError("Fill in every field — max marks must be greater than zero.");
      return;
    }

    setIsSubmitting(true);
    try {
      await assignmentsApi.update(assignmentId, {
        title: title.trim(),
        description: description.trim(),
        deadline: new Date(deadline).toISOString(),
        maxMarks
      });
      router.push("/teacher");
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not update the assignment.");
    } finally {
      setIsSubmitting(false);
    }
  }

  if (state.status === "loading") return <p className="text-gray-500">Loading...</p>;
  if (state.status === "error") {
    return <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{state.message}</p>;
  }

  return (
    <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
      <h2 className="mb-4 text-lg font-semibold">Edit Assignment</h2>
      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label htmlFor="title" className="mb-1 block text-sm font-medium">Title</label>
          <input
            id="title"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
          />
        </div>

        <div>
          <label htmlFor="description" className="mb-1 block text-sm font-medium">Description</label>
          <textarea
            id="description"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            rows={4}
            className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label htmlFor="deadline" className="mb-1 block text-sm font-medium">Deadline</label>
            <input
              id="deadline"
              type="datetime-local"
              value={deadline}
              onChange={(e) => setDeadline(e.target.value)}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
            />
          </div>
          <div>
            <label htmlFor="maxMarks" className="mb-1 block text-sm font-medium">Max Marks</label>
            <input
              id="maxMarks"
              type="number"
              min={1}
              value={maxMarks}
              onChange={(e) => setMaxMarks(Number(e.target.value))}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
            />
          </div>
        </div>

        {error && <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</p>}

        <button
          type="submit"
          disabled={isSubmitting}
          className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
        >
          {isSubmitting ? "Saving..." : "Save Changes"}
        </button>
      </form>
    </div>
  );
}
