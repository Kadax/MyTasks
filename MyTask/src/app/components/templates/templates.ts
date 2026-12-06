import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { TaskTemplate } from '../../models/TaskTemplate';
import { TaskService } from '../../services/task.service';

type FixedFilter = 'all' | 'fixed' | 'regular';

@Component({
  selector: 'app-templates',
  templateUrl: './templates.html',
  styleUrls: ['./templates.scss'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatIconModule,
    MatSelectModule,
    MatTableModule,
    RouterLink,
  ],
})
export class TemplatesComponent implements OnInit {
  readonly taskService = inject(TaskService);
  private readonly fb = inject(FormBuilder);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly filterForm = this.fb.group({
    statusId: this.fb.control<number | 'all'>('all'),
    fixed: this.fb.control<FixedFilter>('all'),
    includeArchived: this.fb.control<boolean>(false),
  });

  displayedColumns = [
    'id',
    'title',
    'status',
    'type',
    'executor',
    'plannedTime',
    'recurrence',
    'actions',
  ];

  allTemplates: TaskTemplate[] = [];
  templates: TaskTemplate[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadTemplates();
  }

  loadTemplates(): void {
    const includeArchived = this.filterForm.controls.includeArchived.value ?? false;

    this.loading = true;
    this.errorMessage = '';

    this.taskService.GetTemplates(includeArchived).subscribe({
      next: (items) => {
        this.allTemplates = items ?? [];
        this.applyFilters();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        this.allTemplates = [];
        this.templates = [];
        this.errorMessage = this.getErrorMessage(error);
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }

  applyFilters(): void {
    const { statusId, fixed } = this.filterForm.getRawValue();

    this.templates = this.allTemplates.filter((template) => {
      if (statusId !== 'all' && template.statusId !== statusId) {
        return false;
      }

      if (fixed === 'fixed' && template.isFixed !== true) {
        return false;
      }

      if (fixed === 'regular' && template.isFixed === true) {
        return false;
      }

      return true;
    });
  }

  resetFilters(): void {
    this.filterForm.reset({
      statusId: 'all',
      fixed: 'all',
      includeArchived: false,
    });
    this.loadTemplates();
  }

  statusName(statusId: number): string {
    return this.taskService.statuses.find((status) => status.id === statusId)?.name ?? '—';
  }

  typeName(template: TaskTemplate): string {
    return (
      template.typeTask?.name ??
      this.taskService.getTypeTaskName(template.taskTypesId) ??
      '—'
    );
  }

  typeColor(template: TaskTemplate): string {
    return (
      template.typeTask?.color ??
      this.taskService.getTypeTaskColor(template.taskTypesId) ??
      'var(--border-strong)'
    );
  }

  executorName(template: TaskTemplate): string {
    return (
      template.executor?.name ??
      this.taskService.executors.find((executor) => executor.id === template.executorId)?.name ??
      '—'
    );
  }

  formatMinutes(minutes: number | null | undefined): string {
    const value = Number(minutes) || 0;

    if (!value) {
      return '0m';
    }

    const hours = Math.floor(value / 60);
    const rest = value - hours * 60;

    if (hours === 0) {
      return `${rest}m`;
    }

    return rest === 0 ? `${hours}h` : `${hours}h ${rest}m`;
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

    return candidate?.message ?? 'Не удалось загрузить шаблоны';
  }
}
