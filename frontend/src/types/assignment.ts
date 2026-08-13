export type AssignmentStatus = "Draft" | "Published";

export interface Assignment {
  id: number;
  title: string;
  description: string;
  deadline: string;
  maxMarks: number;
  status: AssignmentStatus;
  subjectId: number;
  subjectName: string;
  classId: number;
  className: string;
  teacherId: number;
  teacherName: string;
  createdAt: string;
}

export interface CreateAssignmentRequest {
  title: string;
  description: string;
  deadline: string;
  maxMarks: number;
  subjectId: number;
  publishImmediately: boolean;
}

export interface UpdateAssignmentRequest {
  title: string;
  description: string;
  deadline: string;
  maxMarks: number;
}
