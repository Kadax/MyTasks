import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import {
  CdkDragDrop,
  DragDropModule,
  moveItemInArray,
  transferArrayItem,
} from '@angular/cdk/drag-drop';
import { CommonModule } from '@angular/common';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MyTask } from '../../models/task.model';
import { TaskService } from '../../services/task.service';
import { TaskDialogComponent } from '../task-dialog/task-dialog';

@Component({
  selector: 'app-kanban-board',
  templateUrl: './kanban-board.html',
  styleUrls: ['./kanban-board.scss'],
  imports: [CommonModule, DragDropModule, MatDialogModule, MatIconModule],
})
export class KanbanBoardComponent implements OnInit {
  readonly quickTimes = [15, 60, 120, 240];
  tasksByStatus = new Map<number, MyTask[]>();
  isUpdate = true;

  constructor(
    public taskService: TaskService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.update();

    setInterval(() => {
      if (this.isUpdate) {
        this.update();
        this.isUpdate = false;
        this.cdr.markForCheck();
      }
    }, 1000);

    this.taskService.GetListTasks().subscribe(() => {
      this.isUpdate = true;
    });
  }

  get statusKeys(): string[] {
    return this.taskService.getStatuses().map((status) => `status-${status.id}`);
  }

  update(): void {
    this.taskService.statuses.forEach((status) => {
      this.tasksByStatus.set(status.id, this.taskService.getTasksByStatus(status));
    });
  }

  tasksFor(statusId: number): MyTask[] {
    return this.tasksByStatus.get(statusId) ?? [];
  }

  drop(event: CdkDragDrop<MyTask[]> | any, targetStatusKey: number): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
      this.taskService.updateTaskOrder(event.container.data);
      return;
    }

    this.taskService.updateTaskStatus(
      event.item.data.id,
      this.taskService.statuses.find((status) => status.id === targetStatusKey),
    );

    transferArrayItem(
      event.previousContainer.data,
      event.container.data,
      event.previousIndex,
      event.currentIndex,
    );
  }

  openTaskDialog(task: MyTask | null): void {
    const dialogRef = this.dialog.open(TaskDialogComponent, {
      width: '640px',
      maxWidth: 'calc(100vw - 24px)',
      panelClass: 'task-dialog-panel',
      data: task,
    });

    dialogRef.componentInstance.taskChangeEvent.subscribe(() => {
      this.isUpdate = true;
    });
  }

  AddTime(task: MyTask, time: number): void {
    if (task.id && task.id !== 0) {
      this.taskService.AddTime(task.id, time).subscribe({
        next: (data) => {
          task.totalTime = data;
          this.cdr.markForCheck();
        },
        error: (error) => {
          console.error('Не удалось добавить время', error);
        },
      });
    }
  }

  timeLabel(minutes: number): string {
    return minutes < 60 ? `${minutes}m` : `${minutes / 60}h`;
  }

  totalTime(time: number | undefined): string {
    if (time) {
      const hours = Math.floor(time / 60);
      const minutes = time - hours * 60;

      return `${hours}h${minutes !== 0 ? ` ${minutes}m` : ''}`;
    }

    return '-';
  }
}
