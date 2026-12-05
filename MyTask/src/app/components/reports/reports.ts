import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { RouterLink } from '@angular/router';
import { MyTask } from '../../models/task.model';
import { ReportFilterDTO } from '../../models/ReportFilterDTO';
import { TaskReportItemDTO } from '../../models/TaskReportItemDTO';
import { TimeSpentReportItemDTO } from '../../models/TimeSpentReportItemDTO';
import { TaskService } from '../../services/task.service';

type FixedFilter = 'all' | 'fixed' | 'regular';

interface ReportRow {
  task: MyTask;
  timeSpents: TimeSpentReportItemDTO[];
  totalMinutes: number;
}

interface DailyTotal {
  key: string;
  label: string;
  fullLabel: string;
  minutes: number;
  height: number;
}

function atStartOfDay(value: Date): Date {
  return new Date(value.getFullYear(), value.getMonth(), value.getDate());
}

function currentMonthStart(): Date {
  const now = new Date();
  return new Date(now.getFullYear(), now.getMonth(), 1);
}

function periodRangeValidator(control: AbstractControl): ValidationErrors | null {
  const start = control.get('periodStart')?.value as Date | null;
  const end = control.get('periodEnd')?.value as Date | null;

  if (start && end && atStartOfDay(end) < atStartOfDay(start)) {
    return { periodRange: true };
  }

  return null;
}

@Component({
  selector: 'app-reports',
  templateUrl: './reports.html',
  styleUrls: ['./reports.scss'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatDatepickerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatNativeDateModule,
    MatSelectModule,
    RouterLink,
  ],
})
export class ReportsComponent implements OnInit {
  readonly taskService = inject(TaskService);
  private readonly fb = inject(FormBuilder);

  readonly maxDate = atStartOfDay(new Date());

  readonly filterForm = this.fb.group(
    {
      periodStart: this.fb.control<Date | null>(currentMonthStart(), Validators.required),
      periodEnd: this.fb.control<Date | null>(atStartOfDay(new Date())),
      statusIds: this.fb.control<number[]>([]),
      typeIds: this.fb.control<number[]>([]),
      fixed: this.fb.control<FixedFilter>('all'),
      includeArchived: this.fb.control<boolean>(false),
    },
    { validators: periodRangeValidator },
  );

  rows: ReportRow[] = [];
  dailyTotals: DailyTotal[] = [];

  totalMinutes = 0;
  axisMaxMinutes = 60;
  busiestDayLabel = '-';

  loading = false;
  hasLoaded = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadReport();
  }

  get axisMaxLabel(): string {
    return this.formatMinutes(this.axisMaxMinutes);
  }

  get axisMidLabel(): string {
    return this.formatMinutes(Math.round(this.axisMaxMinutes / 2));
  }

  loadReport(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }

    const value = this.filterForm.getRawValue();
    const start = value.periodStart;

    if (!start) {
      this.filterForm.controls.periodStart.markAsTouched();
      return;
    }

    const filter = new ReportFilterDTO();
    filter.periodStart = this.toIsoDate(start);
    filter.periodEnd = value.periodEnd ? this.toIsoDate(value.periodEnd) : null;
    filter.statusIds = value.statusIds ?? [];
    filter.typeIds = value.typeIds ?? [];
    filter.isFixed =
      (value.fixed ?? 'all') === 'all' ? null : (value.fixed ?? 'all') === 'fixed';
    filter.includeArchived = value.includeArchived ?? false;

    this.loading = true;
    this.errorMessage = '';

    this.taskService.GetReport(filter).subscribe({
      next: (items) => {
        this.rows = this.buildRows(items);
        this.totalMinutes = this.rows.reduce((sum, row) => sum + row.totalMinutes, 0);
        this.dailyTotals = this.buildDailyTotals(items, start, value.periodEnd);
        this.loading = false;
        this.hasLoaded = true;
      },
      error: (error: unknown) => {
        this.rows = [];
        this.dailyTotals = [];
        this.totalMinutes = 0;
        this.busiestDayLabel = '-';
        this.errorMessage = this.getErrorMessage(error);
        this.loading = false;
        this.hasLoaded = true;
      },
    });
  }

  resetFilters(): void {
    this.filterForm.reset({
      periodStart: currentMonthStart(),
      periodEnd: atStartOfDay(new Date()),
      statusIds: [],
      typeIds: [],
      fixed: 'all',
      includeArchived: false,
    });

    this.loadReport();
  }

  formatMinutes(minutes: number): string {
    if (!minutes) {
      return '0m';
    }

    const hours = Math.floor(minutes / 60);
    const rest = minutes - hours * 60;

    if (hours === 0) {
      return `${rest}m`;
    }

    return rest === 0 ? `${hours}h` : `${hours}h ${rest}m`;
  }

  formatHours(minutes: number): string {
    const hours = minutes / 60;
    return `${Number.isInteger(hours) ? hours : hours.toFixed(1)}h`;
  }

  formatEntryDate(value: string): string {
    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
      return value;
    }

    return `${this.dayLabel(date)}.${date.getFullYear()} ${this.pad(date.getHours())}:${this.pad(
      date.getMinutes(),
    )}`;
  }

  statusName(statusId: number): string {
    return this.taskService.statuses.find((status) => status.id === statusId)?.name ?? '—';
  }

  typeName(task: MyTask): string {
    return task.taskType?.name ?? this.taskService.getTypeTaskName(task.taskTypesId) ?? '—';
  }

  typeColor(task: MyTask): string {
    return (
      task.taskType?.color ??
      this.taskService.getTypeTaskColor(task.taskTypesId) ??
      'var(--border-strong)'
    );
  }

  executorName(task: MyTask): string {
    return (
      task.executor?.name ??
      this.taskService.executors.find((executor) => executor.id === task.executorId)?.name ??
      '—'
    );
  }

  trackEntry(index: number, entry: TimeSpentReportItemDTO): string {
    return `${entry.date}-${index}`;
  }

  private buildRows(items: TaskReportItemDTO[]): ReportRow[] {
    return items.map((item) => {
      const timeSpents = item.timeSpents ?? [];

      return {
        task: item.task,
        timeSpents,
        totalMinutes: timeSpents.reduce(
          (sum, entry) => sum + (Number(entry.timeSpent) || 0),
          0,
        ),
      };
    });
  }

  private buildDailyTotals(
    items: TaskReportItemDTO[],
    start: Date,
    end: Date | null,
  ): DailyTotal[] {
    const minutesByDay = new Map<string, number>();

    for (const item of items) {
      for (const entry of item.timeSpents ?? []) {
        const date = new Date(entry.date);

        if (Number.isNaN(date.getTime())) {
          continue;
        }

        const key = this.dayKey(date);
        minutesByDay.set(key, (minutesByDay.get(key) ?? 0) + (Number(entry.timeSpent) || 0));
      }
    }

    const startDay = atStartOfDay(start);
    const endDay = atStartOfDay(end ?? new Date());

    if (endDay < startDay) {
      this.axisMaxMinutes = 60;
      this.busiestDayLabel = '-';
      return [];
    }

    const days: Array<{ date: Date; minutes: number }> = [];

    for (
      let cursor = new Date(startDay);
      cursor <= endDay;
      cursor.setDate(cursor.getDate() + 1)
    ) {
      days.push({
        date: new Date(cursor),
        minutes: minutesByDay.get(this.dayKey(cursor)) ?? 0,
      });
    }

    const maxMinutes = days.reduce((max, day) => Math.max(max, day.minutes), 0);
    const busiestDay = days.find((day) => day.minutes === maxMinutes);

    this.axisMaxMinutes = this.niceAxisMax(maxMinutes);
    this.busiestDayLabel =
      maxMinutes > 0 && busiestDay
        ? `${this.dayLabel(busiestDay.date)} · ${this.formatMinutes(maxMinutes)}`
        : '-';

    return days.map((day) => ({
      key: this.dayKey(day.date),
      label: this.pad(day.date.getDate()),
      fullLabel: this.fullDate(day.date),
      minutes: day.minutes,
      height: this.axisMaxMinutes > 0 ? (day.minutes / this.axisMaxMinutes) * 100 : 0,
    }));
  }

  private niceAxisMax(minutes: number): number {
    if (minutes <= 0) {
      return 60;
    }

    const step = minutes <= 120 ? 30 : minutes <= 480 ? 60 : 120;
    return Math.ceil(minutes / step) * step;
  }

  private toIsoDate(value: Date): string {
    return `${value.getFullYear()}-${this.pad(value.getMonth() + 1)}-${this.pad(value.getDate())}`;
  }

  private dayKey(value: Date): string {
    return this.toIsoDate(value);
  }

  private dayLabel(value: Date): string {
    return `${this.pad(value.getDate())}.${this.pad(value.getMonth() + 1)}`;
  }

  private fullDate(value: Date): string {
    return `${this.dayLabel(value)}.${value.getFullYear()}`;
  }

  private pad(value: number): string {
    return value.toString().padStart(2, '0');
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

    return candidate?.message ?? 'Не удалось сформировать отчёт';
  }
}
