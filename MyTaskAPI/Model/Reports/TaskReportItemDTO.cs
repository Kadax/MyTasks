using MyTaskAPI.Model.Tasks;

namespace MyTaskAPI.Model.Reports
{
    public class TaskReportItemDTO
    {
        public MyTask task { get; set; } = null!;

        public List<TimeSpentReportItemDTO> timeSpents { get; set; } = new();
    }
}
