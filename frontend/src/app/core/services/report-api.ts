import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateReportRequest,
  ReportCardResponse,
  ReportResponse,
  UpdateReportRequest,
} from '../models/report.model';

@Injectable({ providedIn: 'root' })
export class ReportApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiBaseUrl}/Reports`;

  getReportCard(rollNumber: string, term: string): Observable<ReportCardResponse> {
    const params = new HttpParams().set('term', term);
    return this.http.get<ReportCardResponse>(
      `${this.url}/card/${encodeURIComponent(rollNumber)}`,
      { params },
    );
  }

  create(request: CreateReportRequest): Observable<ReportResponse> {
    return this.http.post<ReportResponse>(this.url, request);
  }

  update(reportId: number, request: UpdateReportRequest): Observable<ReportResponse> {
    return this.http.put<ReportResponse>(`${this.url}/${reportId}`, request);
  }
}
