"use client";

import { useState, FormEvent, ChangeEvent } from "react";
import { useParams } from "next/navigation";
import { useFetch } from "@/hooks/useFetch";
import { assignmentsApi, submissionsApi } from "@/lib/resources";
import { ApiError } from "@/lib/api-client";
import { Submission } from "@/types/submission";

function formatDateTime(iso: string): string {
  return new Date(iso).toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}

export default function AssignmentDetailPage() {
  const params = useParams<{ id: string }>();
  const assignmentId = Number(params.id);

  const { state: assignmentState } = useFetch(() => assignmentsApi.getById(assignmentId), [assignmentId]);

  // A student may not have submitted yet — a 404 here is an expected,
  // non-error case, not a failure to surface as an error banner.
  const { state: submissionState, refetch: refetchSubmission } = useFetch<Submission | null>(
    () =>
      submissionsApi.getMine(assignmentId).catch((err) => {
        if (err instanceof ApiError && err.status === 404) return null;
        throw err;
      }),
    [assignmentId]
  );

  const [textAnswer, setTextAnswer] = useState("");
  const [file, setFile] = useState<File | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  function handleFileChange(event: ChangeEvent<HTMLInputElement>): void {
    setFile(event.target.files?.[0] ?? null);
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>): Promise<void> {
    event.preventDefault();
    setFormError(null);

    if (!textAnswer.trim() && !file) {
      setFormError("Provide a text answer, a file, or both.");
      return;
    }

    setIsSubmitting(true);
    try {
      await submissionsApi.submit(assignmentId, textAnswer.trim(), file);
      setTextAnswer("");
      setFile(null);
      refetchSubmission();
    } catch (err) {
      setFormError(err instanceof ApiError ? err.message : "Could not submit. Please try again.");
    } finally {
      setIsSubmitting(false);
    }
  }

  if (assignmentState.status === "loading") {
    return <p className="text-gray-500">Loading...</p>;
  }
  if (assignmentState.status === "error") {
    return <p className="rounded-md bg-red-50 p-3 text-sm text-red-700">{assignmentState.message}</p>;
  }

  const assignment = assignmentState.data;
  const isPastDeadline = new Date(assignment.deadline).getTime() < Date.now();
  const existingSubmission =
    submissionState.status === "success" ? submissionState.data : null;

  return (
    <div className="space-y-6">
      <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
        <h2 className="text-lg font-semibold">{assignment.title}</h2>
        <p className="mt-1 text-sm text-gray-500">
          {assignment.subjectName} · {assignment.className} · Max marks: {assignment.maxMarks}
        </p>
        <p className="mt-3 whitespace-pre-wrap text-sm">{assignment.description}</p>
        <p className="mt-3 text-sm font-medium text-gray-700">
          Deadline: {formatDateTime(assignment.deadline)}
          {isPastDeadline && <span className="ml-2 text-red-600">(passed)</span>}
        </p>
      </div>

      {existingSubmission && (
        <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
          <h3 className="font-medium">Your Submission</h3>
          <p className="mt-1 text-sm text-gray-500">
            Status: <span className="font-medium">{existingSubmission.status}</span> · Submitted{" "}
            {formatDateTime(existingSubmission.submittedAt)}
          </p>
          {existingSubmission.textAnswer && (
            <p className="mt-2 whitespace-pre-wrap text-sm">{existingSubmission.textAnswer}</p>
          )}
          {existingSubmission.hasFile && (
            <button
              onClick={() =>
                submissionsApi.downloadFile(existingSubmission.id, existingSubmission.fileName ?? "submission")
              }
              className="mt-2 text-sm font-medium text-blue-600 hover:underline"
            >
              Download attached file ({existingSubmission.fileName})
            </button>
          )}

          {existingSubmission.status === "Graded" && (
            <div className="mt-4 rounded-md bg-green-50 p-3">
              <p className="text-sm font-medium text-green-800">
                Marks: {existingSubmission.marks} / {existingSubmission.maxMarks}
              </p>
              {existingSubmission.feedback && (
                <p className="mt-1 text-sm text-green-800">Feedback: {existingSubmission.feedback}</p>
              )}
            </div>
          )}
        </div>
      )}

      {!isPastDeadline && (
        <div className="rounded-lg border border-gray-200 bg-white p-5 shadow-sm">
          <h3 className="mb-3 font-medium">
            {existingSubmission ? "Update Your Submission" : "Submit Your Answer"}
          </h3>
          <form onSubmit={handleSubmit} className="space-y-3">
            <div>
              <label htmlFor="textAnswer" className="mb-1 block text-sm font-medium">
                Answer
              </label>
              <textarea
                id="textAnswer"
                value={textAnswer}
                onChange={(e) => setTextAnswer(e.target.value)}
                rows={5}
                className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                placeholder="Type your answer here..."
              />
            </div>

            <div>
              <label htmlFor="file" className="mb-1 block text-sm font-medium">
                Attach a file (optional)
              </label>
              <input
                id="file"
                type="file"
                onChange={handleFileChange}
                className="block w-full text-sm"
                accept=".pdf,.doc,.docx,.txt,.jpg,.jpeg,.png"
              />
              <p className="mt-1 text-xs text-gray-400">PDF, DOC, DOCX, TXT, JPG, or PNG — up to 10MB.</p>
            </div>

            {formError && (
              <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-700">{formError}</p>
            )}

            <button
              type="submit"
              disabled={isSubmitting}
              className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
            >
              {isSubmitting ? "Submitting..." : existingSubmission ? "Update Submission" : "Submit"}
            </button>
          </form>
        </div>
      )}
    </div>
  );
}
