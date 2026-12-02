using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTaskAPI.Model.Reports;
using MyTaskAPI.Services;

namespace MyTaskAPI.Controllers.Reports
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ITasksService _tasksService;

        public ReportsController(ITasksService tasksService)
        {
            _tasksService = tasksService;
        }

        [HttpPost]
        public async Task<ActionResult<List<TaskReportItemDTO>>> GetReport([FromBody] ReportFilterDTO filter)
        {
            try
            {
                var report = await _tasksService.GetTaskReport(filter);
                return Ok(report);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
