import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TaskTemplate } from '../../models/TaskTemplate';
import { TaskService } from '../../services/task.service';

@Component({
  selector: 'app-template-editor',
  templateUrl: './template-editor.html',
  styleUrls: ['./template-editor.scss'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatSelectModule,
    RouterLink,
  ],
})
export class TemplateEditorComponent implements OnInit {
  readonly taskService = inject(TaskService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  templateId: number | null = null;
  loading = false;
  saving = false;
  errorMessage = '';

  readonly form = this.fb.group({
    title: this.fb.nonNullable.control('', [
      Validators.required,
      Validators.maxLength(200),
    ]),
    description: this.fb.control<string | null>(null),
    statusId: this.fb.control<number | null>(null, [Validators.required]),
    executorId: this.fb.control<number | null>(null),
    taskTypesId: this.fb.control<number | null>(null),
    plannedTime: this.fb.nonNullable.control(0, [
      Validators.required,
      Validators.min(0),
    ]),
    deadlineDays: this.fb.control<number | null>(null, [Validators.min(0)]),
    recurrenceInterva: this.fb.nonNullable.control(0, [Validators.min(0)]),
    isFixed: this.fb.nonNullable.control(false),
    isArchive: this.fb.nonNullable.control(false),
  });

  get isEdit(): boolean {
    return this.templateId !== null;
  }

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const id = Number(params.get('id'));

      this.templateId = Number.isInteger(id) && id > 0 ? id : null;
      this.errorMessage = '';

      if (this.templateId !== null) {
        this.loadTemplate(this.templateId);
      } else {
        this.prepareCreate();
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    if (value.statusId === null) {
      this.form.controls.statusId.markAsTouched();
      return;
    }

    const payload = new TaskTemplate();
    payload.id = this.templateId ?? 0;
    payload.title = value.title.trim();
    payload.description = value.description?.trim() || null;
    payload.statusId = value.statusId;
    payload.executorId = value.executorId;
    payload.taskTypesId = value.taskTypesId;
    payload.plannedTime = Number(value.plannedTime) || 0;
    payload.deadlineDays = value.deadlineDays;
    payload.recurrenceInterva = Number(value.recurrenceInterva) || 0;
    payload.isFixed = value.isFixed;
    payload.isArchive = value.isArchive;

    this.saving = true;
    this.errorMessage = '';

    const request =
      this.templateId !== null
        ? this.taskService.UpdateTemplate(payload)
        : this.taskService.CreateTemplate(payload);

    request.subscribe({
      next: () => {
        this.saving = false;
        void this.router.navigate(['/templates']);
      },
      error: (error: unknown) => {
        this.saving = false;
        this.errorMessage = this.getErrorMessage(error);
        this.cdr.detectChanges();
      },
    });
  }

  private prepareCreate(): void {
    this.loading = false;
    this.saving = false;
    this.form.reset({
      title: '',
      description: null,
      statusId: null,
      executorId: null,
      taskTypesId: null,
      plannedTime: 0,
      deadlineDays: null,
      recurrenceInterva: 0,
      isFixed: false,
      isArchive: false,
    });

    if (this.taskService.statuses.length === 0) {
      this.taskService.GetListStatuses().subscribe({
        next: () => {
          this.selectDefaultStatus();
          this.cdr.detectChanges();
        },
        error: () => {
          // Список статусов может быть недоступен — пользователь выберет вручную.
        },
      });
    } else {
      this.selectDefaultStatus();
    }
  }

  private selectDefaultStatus(): void {
    if (this.form.controls.statusId.value !== null) {
      return;
    }

    const status = this.taskService.getStatuses()[0] ?? this.taskService.statuses[0];

    if (status) {
      this.form.controls.statusId.setValue(status.id);
    }
  }

  private loadTemplate(id: number): void {
    this.loading = true;
    this.saving = false;

    this.taskService.GetTemplate(id).subscribe({
      next: (template) => {
        this.form.reset({
          title: template.title ?? '',
          description: template.description ?? null,
          statusId: template.statusId ?? null,
          executorId: template.executorId ?? null,
          taskTypesId: template.taskTypesId ?? null,
          plannedTime: template.plannedTime ?? 0,
          deadlineDays: template.deadlineDays ?? null,
          recurrenceInterva: template.recurrenceInterva ?? 0,
          isFixed: template.isFixed === true,
          isArchive: template.isArchive === true,
        });
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        this.errorMessage = this.getErrorMessage(error);
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }

  private getErrorMessage(error: unknown): string {
    const candidate = error as { error?: unknown; message?: string };

    if (typeof candidate?.error === 'string' && candidate.error.trim()) {
      return candidate.error;
    }

    if (candidate?.error && typeof candidate.error === 'object') {
      const message = (candidate.error as { message?: unknown }).message;

      if (typeof message === 'string') {
        return message;
      }
    }

    return candidate?.message ?? 'Не удалось сохранить шаблон';
  }
}
