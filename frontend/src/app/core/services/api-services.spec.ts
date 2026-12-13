import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { ReportApiService } from './report-api';
import { StudentApiService } from './student-api';
import { SubjectApiService } from './subject-api';

describe('API services', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('requests students and encodes the roll number path parameter', () => {
    const api = TestBed.inject(StudentApiService);

    api.getAll('Class 10').subscribe();
    const listRequest = http.expectOne(
      `${environment.apiBaseUrl}/Students?className=Class%2010`,
    );
    expect(listRequest.request.method).toBe('GET');
    listRequest.flush([]);

    api.getByRollNumber('ROLL/10').subscribe();
    const studentRequest = http.expectOne(
      `${environment.apiBaseUrl}/Students/ROLL%2F10`,
    );
    expect(studentRequest.request.method).toBe('GET');
    studentRequest.flush({
      studentId: 1,
      rollNumber: 'ROLL/10',
      fullName: 'Test Student',
      className: 'Class 10',
      createdAt: null,
    });
  });

  it('creates and updates students through their API resource', () => {
    const api = TestBed.inject(StudentApiService);
    const student = {
      rollNumber: 'STU-1',
      fullName: 'Test Student',
      className: 'Class 10',
    };

    api.create(student).subscribe();
    const createRequest = http.expectOne(`${environment.apiBaseUrl}/Students`);
    expect(createRequest.request.method).toBe('POST');
    expect(createRequest.request.body).toEqual(student);
    createRequest.flush({ studentId: 1, ...student, createdAt: null });

    api.update('STU-1', { ...student, rollNumber: 'STU-2' }).subscribe();
    const updateRequest = http.expectOne(`${environment.apiBaseUrl}/Students/STU-1`);
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body.rollNumber).toBe('STU-2');
    updateRequest.flush({ studentId: 1, ...student, rollNumber: 'STU-2', createdAt: null });
  });

  it('uses the report-card route and passes the exam term as a query parameter', () => {
    const api = TestBed.inject(ReportApiService);

    api.getReportCard('STU-1', 'Final-2026').subscribe();
    const request = http.expectOne(
      `${environment.apiBaseUrl}/Reports/card/STU-1?term=Final-2026`,
    );
    expect(request.request.method).toBe('GET');
    request.flush({
      rollNumber: 'STU-1',
      fullName: 'Test Student',
      className: 'Class 10',
      examTerm: 'Final-2026',
      subjects: [],
      summary: {
        totalObtained: 0,
        totalMax: 0,
        percentage: 0,
        overallGrade: 'D',
        resultStatus: 'PASS',
      },
    });
  });

  it('posts subject requests to the matching API route', () => {
    const api = TestBed.inject(SubjectApiService);
    const subject = {
      subjectCode: 'MAT101',
      subjectName: 'Mathematics',
      maxMarks: 100,
      passMarks: 40,
    };

    api.create(subject).subscribe();
    const request = http.expectOne(`${environment.apiBaseUrl}/Subjects`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(subject);
    request.flush({ subjectId: 1, ...subject });
  });

  it('updates subjects using their subject code route', () => {
    const api = TestBed.inject(SubjectApiService);
    const subject = {
      subjectCode: 'MAT101',
      subjectName: 'Mathematics',
      maxMarks: 100,
      passMarks: 40,
    };

    api.update('MAT101', subject).subscribe();
    const request = http.expectOne(`${environment.apiBaseUrl}/Subjects/MAT101`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(subject);
    request.flush({ subjectId: 1, ...subject });
  });

  it('creates and updates report entries through their API resource', () => {
    const api = TestBed.inject(ReportApiService);
    const report = {
      rollNumber: 'STU-1',
      subjectCode: 'MAT101',
      examTerm: 'Final-2026',
      marksObtained: 81,
    };
    const response = {
      reportId: 42,
      studentId: 1,
      rollNumber: report.rollNumber,
      studentName: 'Test Student',
      subjectId: 1,
      subjectCode: report.subjectCode,
      subjectName: 'Mathematics',
      examTerm: report.examTerm,
      marksObtained: report.marksObtained,
    };

    api.create(report).subscribe();
    const createRequest = http.expectOne(`${environment.apiBaseUrl}/Reports`);
    expect(createRequest.request.method).toBe('POST');
    expect(createRequest.request.body).toEqual(report);
    createRequest.flush(response);

    api.update(42, report).subscribe();
    const updateRequest = http.expectOne(`${environment.apiBaseUrl}/Reports/42`);
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body).toEqual(report);
    updateRequest.flush(response);
  });
});
