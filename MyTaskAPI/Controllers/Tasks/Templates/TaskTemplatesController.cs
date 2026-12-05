using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTaskAPI.Model.Tasks;
using MyTaskAPI.Services;

namespace MyTaskAPI.Controllers.Tasks.Templates
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskTemplatesController : ControllerBase
    {
        private readonly ITasksService _tasksService;

        public TaskTemplatesController(ITasksService tasksService)
        {
            _tasksService = tasksService;
        }

        [HttpGet]
        public async Task<List<TaskTemplate>> GetTemplates([FromQuery] bool includeArchived = false)
        {
            return await _tasksService.GetTemplates(includeArchived);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskTemplate>> GetTemplate(int id)
        {
            var template = await _tasksService.GetTemplateById(id);
            if (template == null)
            {
                return NotFound();
            }

            return Ok(template);
        }

        [HttpPost]
        public async Task<ActionResult<TaskTemplate>> CreateTemplate([FromBody] TaskTemplate template)
        {
            var created = await _tasksService.CreateTemplate(template);

            return CreatedAtAction(nameof(GetTemplate), new { id = created.id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskTemplate>> UpdateTemplate(int id, [FromBody] TaskTemplate template)
        {
            if (id != template.id)
            {
                return BadRequest("id in route and body must match");
            }

            var updated = await _tasksService.UpdateTemplate(template);
            if (updated == null)
            {
                return NotFound();
            }

            return Ok(updated);
        }
    }
}
