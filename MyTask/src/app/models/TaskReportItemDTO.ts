import { MyTask } from './task.model';
import { TimeSpentReportItemDTO } from './TimeSpentReportItemDTO';

export class TaskReportItemDTO {
  task: MyTask = new MyTask();
  timeSpents: TimeSpentReportItemDTO[] = [];
}
