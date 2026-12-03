using Kanban_AKM.Web.Models.DTOs.Columns;

namespace Kanban_AKM.Web.Services;

public interface IColumnService
{
    Task<ColumnDto?> GetColumnByIdAsync(
        long boardId,
        long id,
        CancellationToken cancellationToken = default);

    Task<ColumnDto> CreateAsync(
        long boardId,
        CreateColumnDto request,
        CancellationToken cancellationToken = default);

    Task<ColumnDto?> UpdateAsync(
        long boardId,
        long id,
        UpdateColumnDto request,
        CancellationToken cancellationToken = default);

    Task<ColumnDto?> MoveAsync(
        long boardId,
        long id,
        MoveColumnDto request,
        CancellationToken cancellationToken = default);

    Task<ColumnDeleteResult> DeleteAsync(
        long boardId,
        long id,
        CancellationToken cancellationToken = default);
}

public enum ColumnDeleteResult
{
    Deleted,
    NotFound,
    ContainsTasks
}
