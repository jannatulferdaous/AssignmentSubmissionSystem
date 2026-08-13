export type SubmissionStatus = "Submitted" | "UnderReview" | "Graded";

export interface Submission {
  id: number;
  assignmentId: number;
  assignmentTitle: string;
  studentId: number;
  studentName: string;
  textAnswer: string | null;
  fileName: string | null;
  hasFile: boolean;
  status: SubmissionStatus;
  marks: number | null;
  maxMarks: number;
  feedback: string | null;
  submittedAt: string;
  updatedAt: string | null;
  gradedAt: string | null;
}

export interface GradeSubmissionRequest {
  marks: number;
  feedback: string | null;
  status: SubmissionStatus;
}
