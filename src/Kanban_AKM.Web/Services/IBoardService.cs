using Kanban_AKM.Web.Models.DTOs.Boards;

namespace Kanban_AKM.Web.Services;

public interface IBoardService
{
    Task<BoardDto?> GetBoardByIdAsync(
        long id,
        CancellationToken cancellationToken = default);
    Task<bool> CreateAsync(
        CreateBoardDto request,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(
        long Id,
        UpdateBoardDto request,
        CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(
        DeleteBoardDto request, 
        CancellationToken cancellationToken = default);
}
