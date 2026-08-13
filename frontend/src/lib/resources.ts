import { apiRequest, apiRequestForm, downloadFile } from "@/lib/api-client";
import { Assignment, CreateAssignmentRequest, UpdateAssignmentRequest } from "@/types/assignment";
import { GradeSubmissionRequest, Submission } from "@/types/submission";
import { CreateEnrollmentRequest, CreateTeacherAssignmentRequest, Enrollment, TeacherAssignment } from "@/types/enrollment";
import { CreateUserRequest, User } from "@/types/user";
import { CreateClassRequest, SchoolClass } from "@/types/class";
import { CreateSubjectRequest, Subject } from "@/types/subject";

export const usersApi = {
  getAll: (role?: string) => apiRequest<User[]>(`/users${role ? `?role=${role}` : ""}`),
  create: (body: CreateUserRequest) => apiRequest<User>("/users", { method: "POST", body })
};

export const classesApi = {
  getAll: () => apiRequest<SchoolClass[]>("/classes"),
  create: (body: CreateClassRequest) => apiRequest<SchoolClass>("/classes", { method: "POST", body })
};

export const subjectsApi = {
  getAll: (classId?: number) => apiRequest<Subject[]>(`/subjects${classId ? `?classId=${classId}` : ""}`),
  create: (body: CreateSubjectRequest) => apiRequest<Subject>("/subjects", { method: "POST", body })
};

export const enrollmentsApi = {
  getAll: () => apiRequest<Enrollment[]>("/enrollments"),
  create: (body: CreateEnrollmentRequest) => apiRequest<Enrollment>("/enrollments", { method: "POST", body }),
  remove: (id: number) => apiRequest<void>(`/enrollments/${id}`, { method: "DELETE" })
};

export const teacherAssignmentsApi = {
  // Backend scopes this to the caller's own assignments when called as a Teacher;
  // Admin gets every assignment (optionally filtered) since there's no teacherId param passed here.
  getMine: () => apiRequest<TeacherAssignment[]>("/teacher-assignments"),
  getAll: () => apiRequest<TeacherAssignment[]>("/teacher-assignments"),
  create: (body: CreateTeacherAssignmentRequest) =>
    apiRequest<TeacherAssignment>("/teacher-assignments", { method: "POST", body })
};

export const assignmentsApi = {
  getAll: () => apiRequest<Assignment[]>("/assignments"),
  getById: (id: number) => apiRequest<Assignment>(`/assignments/${id}`),
  create: (body: CreateAssignmentRequest) =>
    apiRequest<Assignment>("/assignments", { method: "POST", body }),
  update: (id: number, body: UpdateAssignmentRequest) =>
    apiRequest<Assignment>(`/assignments/${id}`, { method: "PUT", body }),
  setStatus: (id: number, status: "Draft" | "Published") =>
    apiRequest<Assignment>(`/assignments/${id}/status`, { method: "PATCH", body: status }),
  remove: (id: number) => apiRequest<void>(`/assignments/${id}`, { method: "DELETE" })
};

export const submissionsApi = {
  submit: (assignmentId: number, textAnswer: string, file: File | null) => {
    const formData = new FormData();
    formData.append("textAnswer", textAnswer);
    if (file) formData.append("file", file);
    return apiRequestForm<Submission>(`/assignments/${assignmentId}/submissions`, formData);
  },
  getMine: (assignmentId: number) =>
    apiRequest<Submission>(`/assignments/${assignmentId}/submissions/mine`),
  getForAssignment: (assignmentId: number) =>
    apiRequest<Submission[]>(`/assignments/${assignmentId}/submissions`),
  grade: (submissionId: number, body: GradeSubmissionRequest) =>
    apiRequest<Submission>(`/submissions/${submissionId}/grade`, { method: "PUT", body }),
  downloadFile: (submissionId: number, fileName: string) =>
    downloadFile(`/submissions/${submissionId}/file`, fileName)
};
