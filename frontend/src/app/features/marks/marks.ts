import { ChangeDetectionStrategy, Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ReportResponse } from '../../core/models/report.model';
import { StudentResponse } from '../../core/models/student.model';
import { SubjectResponse } from '../../core/models/subject.model';
import { getApiErrorMessage } from '../../core/services/api-error';
import { ReportApiService } from '../../core/services/report-api';
import { StudentApiService } from '../../core/services/student-api';
import { SubjectApiService } from '../../core/services/subject-api';

@Component({
  selector: 'app-marks',
  imports: [FormsModule, RouterLink],
  templateUrl: './marks.html',
  styleUrl: './marks.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MarksComponent implements OnInit {
  private readonly studentsApi = inject(StudentApiService);
  private readonly subjectsApi = inject(SubjectApiService);
  private readonly reportsApi = inject(ReportApiService);

  readonly students = signal<StudentResponse[]>([]);
  readonly subjects = signal<SubjectResponse[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly success = signal('');
  readonly selectedSubject = computed(
    () => this.subjects().find((subject) => subject.subjectCode === this.subjectCode) ?? null,
  );

  mode: 'create' | 'update' = 'create';
  rollNumber = '';
  subjectCode = '';
  examTerm = 'Final-2026';
  marksObtained: number | null = null;
  reportId: number | null = null;

  ngOnInit(): void {
    void this.loadOptions();
  }

  async loadOptions(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      const [students, subjects] = await Promise.all([
        firstValueFrom(this.studentsApi.getAll()),
        firstValueFrom(this.subjectsApi.getAll()),
      ]);
      this.students.set(students);
      this.subjects.set(subjects);
      this.rollNumber = students[0]?.rollNumber ?? '';
      this.subjectCode = subjects[0]?.subjectCode ?? '';
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.loading.set(false);
    }
  }

  async submit(): Promise<void> {
    if (this.marksObtained === null || !Number.isFinite(this.marksObtained)) {
      this.error.set('Enter a valid mark.');
      return;
    }

    if (this.mode === 'update' && (!this.reportId || this.reportId < 1)) {
      this.error.set('Enter the report ID of the mark you want to update.');
      return;
    }

    this.error.set('');
    this.success.set('');
    this.saving.set(true);
    const request = {
      rollNumber: this.rollNumber.trim(),
      subjectCode: this.subjectCode.trim(),
      examTerm: this.examTerm.trim(),
      marksObtained: this.marksObtained,
    };

    try {
      let report: ReportResponse;
      if (this.mode === 'create') {
        report = await firstValueFrom(this.reportsApi.create(request));
      } else {
        const reportId = this.reportId;
        if (reportId === null || reportId < 1) {
          this.error.set('Enter the report ID of the mark you want to update.');
          return;
        }
        report = await firstValueFrom(this.reportsApi.update(reportId, request));
      }

      this.success.set(
        this.mode === 'create'
          ? `Mark saved. Report ID: ${report.reportId}.`
          : `Report ${report.reportId} updated successfully.`,
      );
      if (this.mode === 'create') {
        this.marksObtained = null;
      }
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.saving.set(false);
    }
  }
}
