namespace MyTaskApp.Models;

public class MyTask
{
    public int id { get; set; }
    public string? title { get; set; }
    public string? description { get; set; }
    public DateTime? deadline { get; set; }
    public int plannedTime { get; set; }
    public bool? isArchive { get; set; }
    public int statusId { get; set; }
    public Status? status { get; set; }
    public int orderNumber { get; set; }
    public int? executorId { get; set; }
    public ExecutorTask? executor { get; set; }
    public int totalTime { get; set; }
    public int? taskTypesId { get; set; }
    public TypeTask? typeTask { get; set; }
    public bool? isFixed { get; set; }
    public string? autorId { get; set; }
    public string? modifiedId { get; set; }
    public DateTime createAt { get; set; }
    public DateTime updateAt { get; set; }
}
