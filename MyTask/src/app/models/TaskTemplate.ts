import { ExecutorTask, TypeTask } from './task.model';

export class TaskTemplate {
  id: number = 0;
  title: string = '';
  description?: string | null;
  deadlineDays?: number | null;
  plannedTime: number = 0;
  isArchive?: boolean | null;
  statusId: number = 0;
  executorId?: number | null;
  executor?: ExecutorTask | null;
  taskTypesId?: number | null;
  typeTask?: TypeTask | null;
  isFixed?: boolean | null;
  recurrenceInterva: number = 0;
  autorId?: string | null;
  modifiedId?: string | null;
  createAt: Date = new Date();
  updateAt: Date = new Date();
}
