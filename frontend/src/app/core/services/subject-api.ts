import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateSubjectRequest,
  SubjectResponse,
  UpdateSubjectRequest,
} from '../models/subject.model';

@Injectable({ providedIn: 'root' })
export class SubjectApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiBaseUrl}/Subjects`;

  getAll(): Observable<SubjectResponse[]> {
    return this.http.get<SubjectResponse[]>(this.url);
  }

  getByCode(subjectCode: string): Observable<SubjectResponse> {
    return this.http.get<SubjectResponse>(`${this.url}/${encodeURIComponent(subjectCode)}`);
  }

  create(request: CreateSubjectRequest): Observable<SubjectResponse> {
    return this.http.post<SubjectResponse>(this.url, request);
  }

  update(subjectCode: string, request: UpdateSubjectRequest): Observable<SubjectResponse> {
    return this.http.put<SubjectResponse>(
      `${this.url}/${encodeURIComponent(subjectCode)}`,
      request,
    );
  }
}
