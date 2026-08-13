export interface Subject {
  id: number;
  name: string;
  classId: number;
  className: string;
}

export interface CreateSubjectRequest {
  name: string;
  classId: number;
}
