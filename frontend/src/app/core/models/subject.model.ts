export interface SubjectResponse {
  subjectId: number;
  subjectCode: string;
  subjectName: string;
  maxMarks: number;
  passMarks: number;
}

export interface CreateSubjectRequest {
  subjectCode: string;
  subjectName: string;
  maxMarks: number;
  passMarks: number;
}

export type UpdateSubjectRequest = CreateSubjectRequest;
