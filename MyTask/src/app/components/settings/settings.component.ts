import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTabsModule } from '@angular/material/tabs';
import { RouterLink } from '@angular/router';
import { Executor } from '../../models/Executor';
import { Status, TypeTask } from '../../models/task.model';
import { TaskService } from '../../services/task.service';

@Component({
  selector: 'app-settings',
  templateUrl: './settings.component.html',
  styleUrls: ['./settings.component.scss'],
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatTabsModule,
    RouterLink,
  ],
})
export class SettingsComponent {
  constructor(public taskService: TaskService) {}

  save(state: Status): void {
    this.taskService.SaveStatus(state).subscribe({
      next: (data) => {
        state.id = data.id;
      },
      error: (error) => {
        console.error('Не удалось сохранить статус', error);
      },
    });
  }

  saveType(type: TypeTask): void {
    this.taskService.SaveTypeTask(type).subscribe({
      next: (data) => {
        type.id = data.id;
      },
      error: (error) => {
        console.error('Не удалось сохранить тип задачи', error);
      },
    });
  }

  saveEx(executor: Executor): void {
    this.taskService.SaveEx(executor).subscribe({
      next: (data) => {
        executor.id = data.id;
      },
      error: (error) => {
        console.error('Не удалось сохранить исполнителя', error);
      },
    });
  }

  addEx(): void {
    this.taskService.AddEx();
  }

  addType(): void {
    this.taskService.AddTypeTask();
  }

  delete(type: TypeTask): void {
    if (type.id !== 0) {
      this.taskService.deleteTypeTask(type.id).subscribe({
        error: (error) => {
          console.error('Не удалось удалить тип задачи', error);
        },
      });
    }

    this.taskService.types = this.taskService.types.filter((item) => item.id !== type.id);
  }
}
