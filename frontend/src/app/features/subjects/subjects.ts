import { ChangeDetectionStrategy, Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { CreateSubjectRequest, SubjectResponse } from '../../core/models/subject.model';
import { getApiErrorMessage } from '../../core/services/api-error';
import { PortalSearchService } from '../../core/services/portal-search';
import { SubjectApiService } from '../../core/services/subject-api';

@Component({
  selector: 'app-subjects',
  imports: [FormsModule],
  templateUrl: './subjects.html',
  styleUrl: './subjects.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SubjectsComponent implements OnInit {
  private readonly api = inject(SubjectApiService);
  readonly search = inject(PortalSearchService);
  readonly subjects = signal<SubjectResponse[]>([]);
  readonly editing = signal<SubjectResponse | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly modalOpen = signal(false);
  readonly error = signal('');
  readonly success = signal('');
  readonly filteredSubjects = computed(() => {
    const query = this.search.query().trim().toLowerCase();
    return this.subjects().filter((subject) =>
      `${subject.subjectCode} ${subject.subjectName}`.toLowerCase().includes(query),
    );
  });

  form: CreateSubjectRequest = this.emptyForm();

  ngOnInit(): void {
    void this.loadSubjects();
  }

  async loadSubjects(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      this.subjects.set(await firstValueFrom(this.api.getAll()));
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

  startEdit(subject: SubjectResponse): void {
    this.editing.set(subject);
    this.form = {
      subjectCode: subject.subjectCode,
      subjectName: subject.subjectName,
      maxMarks: subject.maxMarks,
      passMarks: subject.passMarks,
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
    this.error.set('');
    this.success.set('');

    if (this.form.passMarks > this.form.maxMarks) {
      this.error.set('Pass marks cannot exceed maximum marks.');
      return;
    }

    this.saving.set(true);
    const request = {
      subjectCode: this.form.subjectCode.trim(),
      subjectName: this.form.subjectName.trim(),
      maxMarks: Number(this.form.maxMarks),
      passMarks: Number(this.form.passMarks),
    };

    try {
      const current = this.editing();
      if (current) {
        await firstValueFrom(this.api.update(current.subjectCode, request));
        this.success.set('Subject updated.');
      } else {
        await firstValueFrom(this.api.create(request));
        this.success.set('Subject created.');
      }
      this.modalOpen.set(false);
      await this.loadSubjects();
    } catch (error) {
      this.error.set(getApiErrorMessage(error));
    } finally {
      this.saving.set(false);
    }
  }

  private emptyForm(): CreateSubjectRequest {
    return { subjectCode: '', subjectName: '', maxMarks: 100, passMarks: 40 };
  }
}
