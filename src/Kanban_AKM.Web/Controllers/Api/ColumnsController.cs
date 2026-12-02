using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Kanban_AKM.Web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColumnsController(IColumnService columnService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateColumn(
        [FromBody] CreateColumnDto request,
        CancellationToken cancellationToken)
        {
            var created = await columnService.CreateAsync(request, cancellationToken);

            return created is null
                ? NoContent()
                : BadRequest();
        }

        //[HttpGet("{id:long}")]
        //public async Task<ActionResult<ColumnDto>> GetColumn(
        //    long id,
        //    CancellationToken cancellationToken)
        //{
        //    var task = await columnService.GetColumnByIdAsync(id, cancellationToken);

        //    return task is null
        //        ? NotFound()
        //        : Ok(task);
        //}

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateColumn(
            long id,
            [FromBody] UpdateColumnDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            { return BadRequest("Column title is required."); }

            var updated = await columnService.UpdateAsync(id, request, cancellationToken);

            if (!updated)
            { return NotFound(); }

            var column = await columnService.GetColumnByIdAsync(id, cancellationToken);

            return column is null ? NotFound() : Ok(column);
        }

        [HttpPut("{id:long}/move")]
        public async Task<ActionResult<ColumnDto>> MoveColumn(
            long id, [FromBody] MoveColumnDto request, CancellationToken cancellationToken)
        {
            if (id <= 0 || request.TargetColumnId <= 0)
            {
                return BadRequest("Column, target positionis invalid in its current form.");
            }

            var moved = await ColumnService.MoveAsync(id, request, cancellationToken);
            if (!moved)
            { return NotFound(); }

            var column = await columnService.GetColumnByIdAsync(id, cancellationToken);
            return column is null ? NotFound() : Ok(column);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteColumn(
            long id,
            CancellationToken cancellationToken)
        {
            var deleted = await columnService.DeleteAsync(id, cancellationToken);

            return deleted
                ? NoContent()
                : NotFound();
        }
    }
}
