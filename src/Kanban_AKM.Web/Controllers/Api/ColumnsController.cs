using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Kanban_AKM.Web.Controllers.Api
{
    [Route("api/boards/{boardId:long}/columns")]
    [ApiController]
    public class ColumnsController(IColumnService columnService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ColumnDto>> CreateColumn(
            long boardId,
            [FromBody] CreateColumnDto request,
            CancellationToken cancellationToken)
        {
            if (boardId <= 0)
            {
                return BadRequest("Board ID must be greater than zero.");
            }

            var created = await columnService.CreateAsync(boardId, request, cancellationToken);

            return CreatedAtAction(
                nameof(GetColumn),
                new
                {
                    boardId,
                    columnId = created.Id
                },
                created);
        }

        [HttpGet("{columnId:long}")]
        public async Task<ActionResult<ColumnDto>> GetColumn(
            long boardId,
            long columnId,
            CancellationToken cancellationToken)
        {
            if (boardId <= 0 || columnId <= 0)
            {
                return BadRequest("Board and column IDs must be greater than zero.");
            }

            var column = await columnService.GetColumnByIdAsync(boardId, columnId, cancellationToken);

            return column is null
                ? NotFound()
                : Ok(column);
        }

        [HttpPut("{columnId:long}")]
        public async Task<ActionResult<ColumnDto>> UpdateColumn(
            long boardId,
            long columnId,
            [FromBody] UpdateColumnDto request,
            CancellationToken cancellationToken)
        {
            if (boardId <= 0 || columnId <= 0)
            {
                return BadRequest("Board and column IDs must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            { return BadRequest("Column title is required."); }

            var column = await columnService.UpdateAsync(boardId, columnId, request, cancellationToken);

            return column is null
                ? NotFound() 
                : Ok(column);
        }

        [HttpPut("{columnId:long}/move")]
        public async Task<ActionResult<ColumnDto>> MoveColumn(
            long boardId,
            long columnId, 
            [FromBody] MoveColumnDto request, 
            CancellationToken cancellationToken)
        {
            if (boardId <= 0 || columnId <= 0)
            {
                return BadRequest("Board and column IDs must be greater than zero.");
            }

            if (request.TargetPosition <= 0)
            {
                return BadRequest("Target position is invalid.");
            }

            var column = await columnService.MoveAsync(boardId, columnId, request, cancellationToken);
            
            return column is null
                ? NotFound()
                : Ok(column);
        }

        [HttpDelete("{columnId:long}")]
        public async Task<IActionResult> DeleteColumn(
            long boardId,
            long columnId,
            CancellationToken cancellationToken)
        {
            if (boardId <= 0 || columnId <= 0)
            {
                return BadRequest("Board and column IDs must be greater than zero.");
            }

            var result = await columnService.DeleteAsync(
                boardId,
                columnId,
                cancellationToken);

            return result switch
            {
                ColumnDeleteResult.Deleted => NoContent(),
                ColumnDeleteResult.NotFound => NotFound(),
                ColumnDeleteResult.ContainsTasks => Conflict(
                    "The column must be empty before it can be deleted."),
                _ => Problem("An unexpected column deletion result was returned.")
            };
        }
    }
}
