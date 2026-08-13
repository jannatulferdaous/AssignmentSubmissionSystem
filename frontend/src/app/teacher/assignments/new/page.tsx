"use client";

import { useState, FormEvent } from "react";
import { useRouter } from "next/navigation";
import { useFetch } from "@/hooks/useFetch";
import { assignmentsApi, teacherAssignmentsApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";

export default function NewAssignmentPage() {
  const router = useRouter();
  const { state: subjectsState } = useFetch(() => teacherAssignmentsApi.getMine());

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [deadline, setDeadline] = useState("");
  const [maxMarks, setMaxMarks] = useState(100);
  const [subjectId, setSubjectId] = useState<number | "">("");
  const [publishImmediately, setPublishImmediately] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  function validate(): string | null {
    if (!title.trim()) return "Title is required.";
    if (!description.trim()) return "Description is required.";
    if (!deadline) return "Deadline is required.";
    if (maxMarks <= 0) return "Max marks must be greater than zero.";
    if (subjectId === "") return "Select a subject.";
    return null;
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setError(null);

    const validationError = validate();
    if (validationError) {
      setError(validationError);
      return;
    }

    setIsSubmitting(true);
    try {
      await assignmentsApi.create({
        title: title.trim(),
        description: description.trim(),
        deadline: new Date(deadline).toISOString(),
        maxMarks,
        subjectId: Number(subjectId),
        publishImmediately
      });
      router.push("/teacher");
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not create the assignment.");
    } finally {
      setIsSubmitting(false);
    }
  }

  if (subjectsState.status === "loading") return <p className="text-gray-500">Loading...</p>;
  if (subjectsState.status === "error") {
    return <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{subjectsState.message}</p>;
  }

  if (subjectsState.data.length === 0) {
    return (
      <p className="text-gray-500">
        You aren&apos;t assigned to teach any subjects yet — ask an Admin to assign you to one before creating an assignment.
      </p>
    );
  }

  return (
    <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
      <h2 className="mb-4 text-lg font-semibold">New Assignment</h2>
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

        <div>
          <label htmlFor="subjectId" className="mb-1 block text-sm font-medium">Subject</label>
          <select
            id="subjectId"
            value={subjectId}
            onChange={(e) => setSubjectId(e.target.value ? Number(e.target.value) : "")}
            className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
          >
            <option value="">Select a subject...</option>
            {subjectsState.data.map((ta) => (
              <option key={ta.subjectId} value={ta.subjectId}>
                {ta.subjectName} ({ta.className})
              </option>
            ))}
          </select>
        </div>

        <label className="flex items-center gap-2 text-sm">
          <input
            type="checkbox"
            checked={publishImmediately}
            onChange={(e) => setPublishImmediately(e.target.checked)}
          />
          Publish immediately (otherwise saved as a draft)
        </label>

        {error && <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{error}</p>}

        <button
          type="submit"
          disabled={isSubmitting}
          className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
        >
          {isSubmitting ? "Creating..." : "Create Assignment"}
        </button>
      </form>
    </div>
  );
}
