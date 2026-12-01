using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Kanban_AKM.Web.Models.DTOs.Boards;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Kanban_AKM.Web.Controllers.Api;

[Route("api/boards")]
[ApiController]
public class BoardsController(IBoardService boardService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateBoard(
        [FromBody] CreateBoardDto request,
        CancellationToken cancellationToken)
    {
        var created = await boardService.CreateAsync(request, cancellationToken);

        return created
            ? NoContent()
            : BadRequest();
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<BoardDto>> GetBoard(
        long id,
        CancellationToken cancellationToken)
    {
        var board = await boardService.GetBoardByIdAsync(id, cancellationToken);

        return board is null
            ? NotFound()
            : Ok(board);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateBoard(
        long id,
        [FromBody] UpdateBoardDto request,
        CancellationToken cancellationToken)
    {
        var updated = await boardService.UpdateAsync(id, request, cancellationToken);

        return updated
            ? NoContent()
            : BadRequest();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteBoard(
        long id,
        [FromBody] DeleteBoardDto request,
        CancellationToken cancellationToken)
    {
        var deleted = await boardService.DeleteAsync(
            request with { Id = id },
            cancellationToken);

        return deleted
            ? NoContent()
            : NotFound();
    }
}
