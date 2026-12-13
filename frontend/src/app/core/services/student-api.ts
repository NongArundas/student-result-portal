import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateStudentRequest,
  StudentResponse,
  UpdateStudentRequest,
} from '../models/student.model';

@Injectable({ providedIn: 'root' })
export class StudentApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiBaseUrl}/Students`;

  getAll(className?: string): Observable<StudentResponse[]> {
    const params = className ? new HttpParams().set('className', className) : undefined;
    return this.http.get<StudentResponse[]>(this.url, { params });
  }

  getByRollNumber(rollNumber: string): Observable<StudentResponse> {
    return this.http.get<StudentResponse>(`${this.url}/${encodeURIComponent(rollNumber)}`);
  }

  create(request: CreateStudentRequest): Observable<StudentResponse> {
    return this.http.post<StudentResponse>(this.url, request);
  }

  update(rollNumber: string, request: UpdateStudentRequest): Observable<StudentResponse> {
    return this.http.put<StudentResponse>(
      `${this.url}/${encodeURIComponent(rollNumber)}`,
      request,
    );
  }
}
