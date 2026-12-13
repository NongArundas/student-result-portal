export interface StudentResponse {
  studentId: number;
  rollNumber: string;
  fullName: string;
  className: string;
  createdAt: string | null;
}

export interface CreateStudentRequest {
  rollNumber: string;
  fullName: string;
  className: string;
}

export type UpdateStudentRequest = CreateStudentRequest;
