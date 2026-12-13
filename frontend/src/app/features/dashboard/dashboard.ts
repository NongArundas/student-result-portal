import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ReportCardResponse } from '../../core/models/report.model';
import { StudentResponse } from '../../core/models/student.model';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ReportApiService } from '../../core/services/report-api';
import { StudentApiService } from '../../core/services/student-api';

@Component({
  selector: 'app-dashboard',
  imports: [FormsModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardComponent implements OnInit {
  private readonly studentsApi = inject(StudentApiService);
  private readonly reportsApi = inject(ReportApiService);

  readonly students = signal<StudentResponse[]>([]);
  readonly reportCard = signal<ReportCardResponse | null>(null);
  readonly loadingStudents = signal(true);
  readonly loadingReport = signal(false);
  readonly error = signal('');
  selectedRollNumber = '';
  term = 'Final-2026';

  ngOnInit(): void {
    void this.loadStudents();
  }

  async loadStudents(): Promise<void> {
    this.loadingStudents.set(true);
    this.error.set('');

    try {
      const students = await firstValueFrom(this.studentsApi.getAll());
      this.students.set(students);
      if (students.length > 0) {
        this.selectedRollNumber = students[0].rollNumber;
        await this.loadReportCard();
      }
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.loadingStudents.set(false);
    }
  }

  async loadReportCard(): Promise<void> {
    if (!this.selectedRollNumber.trim() || !this.term.trim()) {
      this.error.set('Select a student and enter an exam term.');
      return;
    }

    this.loadingReport.set(true);
    this.error.set('');
    this.reportCard.set(null);

    try {
      const report = await firstValueFrom(
        this.reportsApi.getReportCard(this.selectedRollNumber.trim(), this.term.trim()),
      );
      this.reportCard.set(report);
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.loadingReport.set(false);
    }
  }
}
