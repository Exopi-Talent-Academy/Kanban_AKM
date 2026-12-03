using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Kanban_AKM.Controllers.Api
{
    [Route("api/tasks")]
    [ApiController]
    public class TasksController(ITaskService taskService) : ControllerBase
    {

        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask(
         [FromBody] CreateTaskDto request,
         CancellationToken cancellationToken)
        {
            var created = await taskService.CreateAsync(request, cancellationToken);

            if (created is null) { return BadRequest("The task details or target column are invalid."); }

            return CreatedAtAction(
                nameof(GetTask),
                new { id = created.Id },
                created);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<TaskDto>> GetTask(
            long id,
            CancellationToken cancellationToken)
        {
            var task = await taskService.GetTaskByIdAsync(id, cancellationToken);

            return task is null
                ? NotFound()
                : Ok(task);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateTask(
            long id,
            [FromBody] UpdateTaskDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                { return BadRequest("Task title is required."); }

            if (request.Priority is < 0 or > 5) 
                { return BadRequest("Priority must be between 0 and 5."); }

            var updated = await taskService.UpdateAsync(id, request, cancellationToken);

            if (!updated)
                { return NotFound(); }

            var task = await taskService.GetTaskByIdAsync(id, cancellationToken);

            return task is null ? NotFound() : Ok(task);
        }

        [HttpPut("{id:long}/move")]
        public async Task<ActionResult<TaskDto>> MoveTask(
            long id, [FromBody] MoveTaskDto request, CancellationToken cancellationToken)
        {
            if (id <= 0 || request.TargetColumnId <= 0)
            {
                return BadRequest("Task, target column or priority is invalid in its current form.");
            }

            var moved = await taskService.MoveAsync(id, request, cancellationToken);
            if (!moved) 
                { return NotFound(); }

            var task = await taskService.GetTaskByIdAsync(id, cancellationToken);
            return task is null ? NotFound() : Ok(task);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteTask(
            long id,
            CancellationToken cancellationToken)
        {
            var deleted = await taskService.DeleteAsync(id, cancellationToken);

            return deleted
                ? NoContent()
                : NotFound();
        }

    }
}
