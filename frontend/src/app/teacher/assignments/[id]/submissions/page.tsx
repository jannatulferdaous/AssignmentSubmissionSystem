"use client";

import { useState } from "react";
import { useParams } from "next/navigation";
import { useFetch } from "@/hooks/useFetch";
import { submissionsApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";
import { Submission, SubmissionStatus } from "@/types/submission";

function formatDateTime(iso: string): string {
  return new Date(iso).toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}

function GradeForm({ submission, onGraded }: { submission: Submission; onGraded: () => void }) {
  const [marks, setMarks] = useState(submission.marks ?? 0);
  const [feedback, setFeedback] = useState(submission.feedback ?? "");
  const [status, setStatus] = useState<SubmissionStatus>(submission.status);
  const [error, setError] = useState<string | null>(null);
  const [isSaving, setIsSaving] = useState(false);

  async function handleSave(): Promise<void> {
    setError(null);

    // Mirrors the backend's 0–MaxMarks rule client-side, so the teacher gets
    // instant feedback instead of a round-trip error for an obvious mistake.
    if (marks < 0 || marks > submission.maxMarks) {
      setError(`Marks must be between 0 and ${submission.maxMarks}.`);
      return;
    }

    setIsSaving(true);
    try {
      await submissionsApi.grade(submission.id, { marks, feedback: feedback.trim() || null, status });
      onGraded();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Could not save the grade.");
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <div className="mt-3 space-y-2 rounded-md bg-gray-50 p-3">
      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="mb-1 block text-xs font-medium">Marks (out of {submission.maxMarks})</label>
          <input
            type="number"
            min={0}
            max={submission.maxMarks}
            value={marks}
            onChange={(e) => setMarks(Number(e.target.value))}
            className="w-full rounded-md border border-gray-300 px-2 py-1 text-sm"
          />
        </div>
        <div>
          <label className="mb-1 block text-xs font-medium">Status</label>
          <select
            value={status}
            onChange={(e) => setStatus(e.target.value as SubmissionStatus)}
            className="w-full rounded-md border border-gray-300 px-2 py-1 text-sm"
          >
            <option value="Submitted">Submitted</option>
            <option value="UnderReview">Under Review</option>
            <option value="Graded">Graded</option>
          </select>
        </div>
      </div>

      <div>
        <label className="mb-1 block text-xs font-medium">Feedback</label>
        <textarea
          value={feedback}
          onChange={(e) => setFeedback(e.target.value)}
          rows={2}
          className="w-full rounded-md border border-gray-300 px-2 py-1 text-sm"
        />
      </div>

      {error && <p className="rounded-md bg-red-50 px-2 py-1 text-xs text-red-700">{error}</p>}

      <button
        onClick={handleSave}
        disabled={isSaving}
        className="rounded-md bg-blue-600 px-3 py-1.5 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
      >
        {isSaving ? "Saving..." : "Save Grade"}
      </button>
    </div>
  );
}

export default function SubmissionsPage() {
  const params = useParams<{ id: string }>();
  const assignmentId = Number(params.id);

  const { state, refetch } = useFetch(
    () => submissionsApi.getForAssignment(assignmentId),
    [assignmentId]
  );

  if (state.status === "loading") return <p className="text-gray-500">Loading submissions...</p>;
  if (state.status === "error") {
    return <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{state.message}</p>;
  }

  if (state.data.length === 0) {
    return <p className="text-gray-500">No student has submitted this assignment yet.</p>;
  }

  return (
    <div className="space-y-3">
      {state.data.map((submission) => (
        <div key={submission.id} className="rounded-lg border border-gray-200 bg-white p-4 shadow-sm">
          <div className="flex items-start justify-between gap-4">
            <div>
              <h3 className="font-medium">{submission.studentName}</h3>
              <p className="text-sm text-gray-500">
                Submitted {formatDateTime(submission.submittedAt)}
                {submission.updatedAt && ` · Updated ${formatDateTime(submission.updatedAt)}`}
              </p>
            </div>
            <span className="shrink-0 rounded-full bg-gray-100 px-2 py-0.5 text-xs font-medium text-gray-600">
              {submission.status}
            </span>
          </div>

          {submission.textAnswer && (
            <p className="mt-2 whitespace-pre-wrap text-sm">{submission.textAnswer}</p>
          )}

          {submission.hasFile && (
            <button
              onClick={() => submissionsApi.downloadFile(submission.id, submission.fileName ?? "submission")}
              className="mt-2 text-sm font-medium text-blue-600 hover:underline"
            >
              Download file ({submission.fileName})
            </button>
          )}

          <GradeForm submission={submission} onGraded={refetch} />
        </div>
      ))}
    </div>
  );
}
