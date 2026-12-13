export interface ReportResponse {
  reportId: number;
  studentId: number;
  rollNumber: string;
  studentName: string;
  subjectId: number;
  subjectCode: string;
  subjectName: string;
  examTerm: string;
  marksObtained: number;
}

export interface CreateReportRequest {
  rollNumber: string;
  subjectCode: string;
  examTerm: string;
  marksObtained: number;
}

export type UpdateReportRequest = CreateReportRequest;

export interface SubjectMarkResponse {
  subjectCode: string;
  subjectName: string;
  marksObtained: number;
  maxMarks: number;
  passMarks: number;
  status: string;
}

export interface ReportSummaryResponse {
  totalObtained: number;
  totalMax: number;
  percentage: number;
  overallGrade: string;
  resultStatus: string;
}

export interface ReportCardResponse {
  rollNumber: string;
  fullName: string;
  className: string;
  examTerm: string;
  subjects: SubjectMarkResponse[];
  summary: ReportSummaryResponse;
}
