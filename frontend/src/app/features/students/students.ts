import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import {
  CreateStudentRequest,
  StudentResponse,
} from '../../core/models/student.model';
import { getApiErrorMessage } from '../../core/services/api-error';
import { PortalSearchService } from '../../core/services/portal-search';
import { StudentApiService } from '../../core/services/student-api';

@Component({
  selector: 'app-students',
  imports: [DatePipe, FormsModule],
  templateUrl: './students.html',
  styleUrl: './students.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StudentsComponent implements OnInit {
  private readonly api = inject(StudentApiService);
  readonly search = inject(PortalSearchService);
  readonly students = signal<StudentResponse[]>([]);
  readonly editing = signal<StudentResponse | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly modalOpen = signal(false);
  readonly error = signal('');
  readonly success = signal('');
  readonly filteredStudents = computed(() => {
    const query = this.search.query().trim().toLowerCase();
    return this.students().filter((student) =>
      `${student.rollNumber} ${student.fullName} ${student.className}`
        .toLowerCase()
        .includes(query),
    );
  });

  form: CreateStudentRequest = this.emptyForm();

  ngOnInit(): void {
    void this.loadStudents();
  }

  async loadStudents(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      this.students.set(await firstValueFrom(this.api.getAll()));
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.loading.set(false);
    }
  }

  startCreate(): void {
    this.editing.set(null);
    this.form = this.emptyForm();
    this.error.set('');
    this.modalOpen.set(true);
  }

  startEdit(student: StudentResponse): void {
    this.editing.set(student);
    this.form = {
      rollNumber: student.rollNumber,
      fullName: student.fullName,
      className: student.className,
    };
    this.error.set('');
    this.modalOpen.set(true);
  }

  closeModal(): void {
    if (!this.saving()) {
      this.modalOpen.set(false);
    }
  }

  async save(): Promise<void> {
    this.saving.set(true);
    this.error.set('');
    this.success.set('');
    const request = {
      rollNumber: this.form.rollNumber.trim(),
      fullName: this.form.fullName.trim(),
      className: this.form.className.trim(),
    };

    try {
      const current = this.editing();
      if (current) {
        await firstValueFrom(this.api.update(current.rollNumber, request));
        this.success.set('Student updated.');
      } else {
        await firstValueFrom(this.api.create(request));
        this.success.set('Student created.');
      }
      this.modalOpen.set(false);
      await this.loadStudents();
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.saving.set(false);
    }
  }

  private emptyForm(): CreateStudentRequest {
    return { rollNumber: '', fullName: '', className: '' };
  }
}
