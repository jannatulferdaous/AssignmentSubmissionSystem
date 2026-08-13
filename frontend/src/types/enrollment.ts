export interface Enrollment {
  id: number;
  studentId: number;
  studentName: string;
  classId: number;
  className: string;
}

export interface CreateEnrollmentRequest {
  studentId: number;
  classId: number;
}

export interface TeacherAssignment {
  id: number;
  teacherId: number;
  teacherName: string;
  subjectId: number;
  subjectName: string;
  classId: number;
  className: string;
}

export interface CreateTeacherAssignmentRequest {
  teacherId: number;
  subjectId: number;
}
