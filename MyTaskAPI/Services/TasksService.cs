using Microsoft.EntityFrameworkCore;
using MyTaskAPI.DTO;
using MyTaskAPI.Model;
using MyTaskAPI.Model.Reports;
using MyTaskAPI.Model.Tasks;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace MyTaskAPI.Services
{
    public class TasksService : ITasksService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TasksService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<MyTask>> GetAllTasks(bool all= false)
        {
            if (all)
                return await _context.Tasks.ToListAsync();
            else
            {
                var t = await _context.Tasks.Where(i => i.isArchive != true).ToListAsync();
                return t;
            }
        }

        public async Task<MyTask> GetTaskById(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task<MyTask> CreateTask(MyTask newTask)
        {
            ClaimsPrincipal userPrincipal = _httpContextAccessor.HttpContext?.User;
            var userid = userPrincipal.Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;

            newTask.autorId = userid;
            newTask.modifiedId = userid;

            _context.Tasks.Add(newTask);
            await _context.SaveChangesAsync();
            return newTask;
        }

        public async Task ChangeStatusTask(int TaskId, int StateId)
        {
            ClaimsPrincipal userPrincipal = _httpContextAccessor.HttpContext?.User;
            var userid = userPrincipal.Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;


            var task = await _context.Tasks.FindAsync(TaskId);
            if (task == null)
            {
                throw new HttpRequestException("Task not found");
            }

            task.statusId = StateId;
            task.modifiedId = userid;

            task.updateAt = DateTime.Now;

            await _context.SaveChangesAsync();

        }

        public async Task OrderTasks(List<MyTaskOrderDTO> tasks)
        {
            foreach (var task in tasks)
            {
                var t = await _context.Tasks.FindAsync(task.taskId);

                if (t != null)
                {
                    t.orderNumber = task.order;
                }
            }

            await _context.SaveChangesAsync();

        }

        public async Task<MyTask> UpdateTask(MyTask mytask)
        {

            ClaimsPrincipal userPrincipal = _httpContextAccessor.HttpContext?.User;
            var userid = userPrincipal.Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;

            var task = await _context.Tasks.FindAsync(mytask.id);
            if (task == null)
            {
                throw new HttpRequestException(HttpRequestError.InvalidResponse);
            }

            task.updateAt = DateTime.Now;
            task.modifiedId = userid;

            task.description = mytask.description;
            task.title = mytask.title;
            task.deadline = mytask.deadline;
            task.plannedTime = mytask.plannedTime;

            task.executorId = mytask.executorId;
            task.statusId = mytask.statusId;

            task.isFixed = mytask.isFixed;
            task.taskTypesId = mytask.taskTypesId;

            await _context.SaveChangesAsync();

            return task;
        }

        public async Task ArchiveTask(int id)
        {
            ClaimsPrincipal userPrincipal = _httpContextAccessor.HttpContext?.User;
            var userid = userPrincipal.Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;


            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                throw new HttpRequestException("Task not found");
            }

            task.modifiedId = userid;

            task.isArchive = true;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                throw new HttpRequestException("Task not found");
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Status>> GetTaskStatus()
        {
            List<Status> statuses = new List<Status>();

            statuses = await _context.TaskStatuses.ToListAsync();

            statuses = statuses.OrderByDescending(i => i.orderNumber).ToList();

            return statuses;
        }

        public async Task<Status> SaveStatus(Status status)
        {
            var s = await _context.TaskStatuses.FindAsync(status.id);
            if (s == null)
            {
                throw new HttpRequestException(HttpRequestError.InvalidResponse);
            }

            s.name = status.name;
            s.orderNumber = status.orderNumber;
            s.isHidden = status.isHidden;

            await _context.SaveChangesAsync();

            return s;
        }

        public async Task<TypeTask> SaveTypeTask(TypeTask type)
        {
            var s = await _context.TypeTasks.FindAsync(type.id);
            if (s == null)
            {
                if(type.id != 0)
                    throw new HttpRequestException(HttpRequestError.InvalidResponse);
                else
                {
                    s = new TypeTask()
                    {
                       name = type.name
                    };
                    await _context.TypeTasks.AddAsync(s);
                }
            }

            s.name = type.name;
            s.color = type.color;

            await _context.SaveChangesAsync();

            return s;
        }

        public async Task DeleteTypeTask(int id)
        {
            var t = await _context.TypeTasks.FindAsync(id);
            if (t == null)
            {
                throw new HttpRequestException("Type not found");
            }

            _context.TypeTasks.Remove(t);
            await _context.SaveChangesAsync();
        }
                                                   
        public async Task<List<TypeTask>> GetTypesTask()
        {
            var types = await _context.TypeTasks.ToListAsync();

            return types;
        }

        public async Task<int> AddTimeSpent(int taskId, int duration)
        {
            ClaimsPrincipal userPrincipal = _httpContextAccessor.HttpContext?.User;
            var userid = userPrincipal.Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier").Value;

            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                throw new HttpRequestException(HttpRequestError.InvalidResponse);
            }

            var v = new TimeSpent()
            {
               taskId = taskId,
               time = duration
            };


            task.modifiedId = userid;


            await _context.TimeSpents.AddAsync(v);
            await _context.SaveChangesAsync();

            var times = await _context.TimeSpents.Where(i => i.taskId == taskId).ToListAsync();

            task.totalTime = times.Sum(i => i.time);

            await _context.SaveChangesAsync();

            return task.totalTime;

        }

        public async Task<List<ExecutorTask>> GetExecutor()
        {
            var executor = await _context.Executors.ToListAsync();
            return executor.OrderBy(i => i.name).ToList();
        }
        public async Task<ExecutorTask> SaveExecutor(ExecutorTask ex)
        {
            var s = await _context.Executors.FindAsync(ex.id);
            if (s == null)
            {
                if (ex.id != 0)
                    throw new HttpRequestException(HttpRequestError.InvalidResponse);
                else
                {
                    s = new ExecutorTask()
                    {
                        name = ex.name   ,
                        createAt = DateTime.Now
                    };
                    await _context.Executors.AddAsync(s);
                }
            }

            s.name = ex.name;
            s.updateAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return s;

        }

        public async Task<List<TaskTemplate>> GetTemplates(bool includeArchived = false)
        {
            var query = _context.Template.AsNoTracking();

            if (!includeArchived)
            {
                query = query.Where(t => t.isArchive != true);
            }

            return await query.OrderBy(t => t.id).ToListAsync();
        }

        public async Task<TaskTemplate?> GetTemplateById(int id)
        {
            return await _context.Template.FindAsync(id);
        }

        public async Task<TaskTemplate> CreateTemplate(TaskTemplate template)
        {
            var userid = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;

            template.id = 0;
            template.autorId = userid;
            template.modifiedId = userid;
            template.createAt = DateTime.Now;
            template.updateAt = DateTime.Now;

            _context.Template.Add(template);
            await _context.SaveChangesAsync();

            return template;
        }

        public async Task<TaskTemplate?> UpdateTemplate(TaskTemplate template)
        {
            var existing = await _context.Template.FindAsync(template.id);
            if (existing == null)
            {
                return null;
            }

            var userid = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(i => i.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;

            existing.modifiedId = userid;
            existing.updateAt = DateTime.Now;

            existing.title = template.title;
            existing.description = template.description;
            existing.deadlineDays = template.deadlineDays;
            existing.plannedTime = template.plannedTime;
            existing.statusId = template.statusId;
            existing.executorId = template.executorId;
            existing.taskTypesId = template.taskTypesId;
            existing.isFixed = template.isFixed;
            existing.isArchive = template.isArchive;
            existing.RecurrenceInterva = template.RecurrenceInterva;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<List<TaskReportItemDTO>> GetTaskReport(ReportFilterDTO filter)
        {
            if (filter.periodStart is null)
            {
                throw new ArgumentException("periodStart is required");
            }

            var periodStart = filter.periodStart.Value;
            var periodEnd = filter.periodEnd ?? DateTime.Now;

            // Если передана только дата (время 00:00), включаем весь последний день.
            var endExclusive = filter.periodEnd.HasValue && periodEnd.TimeOfDay == TimeSpan.Zero
                ? periodEnd.Date.AddDays(1)
                : (DateTime?)null;

            var effectiveEnd = endExclusive ?? periodEnd;
            if (effectiveEnd <= periodStart)
            {
                throw new ArgumentException("periodEnd must be greater than periodStart");
            }

            var query = _context.Tasks.AsNoTracking();

            if (!filter.includeArchived)
            {
                query = query.Where(t => t.isArchive != true);
            }

            var statusIds = filter.statusIds;
            if (statusIds is { Count: > 0 })
            {
                query = query.Where(t => statusIds.Contains(t.statusId));
            }

            var typeIds = filter.typeIds;
            if (typeIds is { Count: > 0 })
            {
                query = query.Where(t => t.taskTypesId.HasValue && typeIds.Contains(t.taskTypesId.Value));
            }

            if (filter.isFixed.HasValue)
            {
                query = query.Where(t => t.isFixed == filter.isFixed.Value);
            }

            var tasks = await query
                .Include(t => t.executor)
                .Include(t => t.TypeTask)
                .OrderBy(t => t.id)
                .ToListAsync();

            var taskIds = tasks.Select(t => t.id).ToList();
            var timeSpentsByTask = new Dictionary<int, List<TimeSpentReportItemDTO>>();

            if (taskIds.Count > 0)
            {
                var timeQuery = _context.TimeSpents
                    .AsNoTracking()
                    .Where(ts => taskIds.Contains(ts.taskId) && ts.createAt >= periodStart);

                if (endExclusive.HasValue)
                {
                    timeQuery = timeQuery.Where(ts => ts.createAt < endExclusive.Value);
                }
                else
                {
                    timeQuery = timeQuery.Where(ts => ts.createAt <= periodEnd);
                }

                var timeSpents = await timeQuery
                    .OrderBy(ts => ts.createAt)
                    .Select(ts => new
                    {
                        ts.taskId,
                        ts.createAt,
                        ts.time
                    })
                    .ToListAsync();

                timeSpentsByTask = timeSpents
                    .GroupBy(ts => ts.taskId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(ts => new TimeSpentReportItemDTO
                        {
                            date = ts.createAt,
                            timeSpent = ts.time
                        }).ToList());
            }

            return tasks.Select(t => new TaskReportItemDTO
            {
                task = t,
                timeSpents = timeSpentsByTask.TryGetValue(t.id, out var items)
                    ? items
                    : new List<TimeSpentReportItemDTO>()
            }).ToList();
        }

    }
}

