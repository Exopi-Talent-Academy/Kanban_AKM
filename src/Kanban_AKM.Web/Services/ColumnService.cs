using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.Entities;
using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Web.Services;

public sealed class ColumnService(KanbanDbContext dbContext) : IColumnService
{
    public async Task<ColumnDto> CreateAsync(
        long boardId,
        CreateColumnDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var title = request.Title?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Column title is required.", nameof(request));
        }

        var board = await dbContext.Boards
            .SingleOrDefaultAsync(board => board.Id == boardId, cancellationToken);

        if (board is null)
        {
            throw new KeyNotFoundException($"Board {boardId} was not found.");
        }

        var column = new ColumnEntity
        {
            Title = title,
            Position = request.Position
        };

        board.Columns.Add(column);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(column);
    }

    public async Task<ColumnDeleteResult> DeleteAsync(
        long boardId,
        long id,
        CancellationToken cancellationToken = default)
    {
        var column = await BoardColumns(boardId, includeTasks: true)
            .SingleOrDefaultAsync(column => column.Id == id, cancellationToken);

        if (column is null)
        {
            return ColumnDeleteResult.NotFound;
        }

        if (column.Tasks.Count != 0)
        {
            return ColumnDeleteResult.ContainsTasks;
        }

        dbContext.Columns.Remove(column);

        await dbContext.SaveChangesAsync(cancellationToken);
        return ColumnDeleteResult.Deleted;
    }

    public async Task<ColumnDto?> GetColumnByIdAsync(
        long boardId,
        long id,
        CancellationToken cancellationToken = default)
    {
        var column = await BoardColumns(boardId, includeTasks: true)
            .AsNoTracking()
            .SingleOrDefaultAsync(column => column.Id == id, cancellationToken);

        return column is null ? null : ToDto(column);
    }

    public async Task<ColumnDto?> MoveAsync(
        long boardId,
        long id,
        MoveColumnDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var columns = await BoardColumns(boardId, includeTasks: true)
            .OrderBy(column => column.Position)
            .ThenBy(column => column.Id)
            .ToListAsync(cancellationToken);

        var column = columns.SingleOrDefault(column => column.Id == id);
        if (column is null || request.TargetPosition < 0 || request.TargetPosition >= columns.Count)
        {
            return null;
        }

        columns.Remove(column);
        columns.Insert(request.TargetPosition, column);

        for (var position = 0; position < columns.Count; position++)
        {
            columns[position].Position = position;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return ToDto(column);
    }

    public async Task<ColumnDto?> UpdateAsync(
        long boardId,
        long id,
        UpdateColumnDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var title = request.Title?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Column title is required.", nameof(request));
        }

        var column = await BoardColumns(boardId, includeTasks: true)
            .SingleOrDefaultAsync(column => column.Id == id, cancellationToken);

        if (column is null)
        {
            return null;
        }

        column.Title = title;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(column);
    }

    private IQueryable<ColumnEntity> BoardColumns(long boardId, bool includeTasks)
    {
        var columns = dbContext.Boards
            .Where(board => board.Id == boardId)
            .SelectMany(board => board.Columns);

        return includeTasks
            ? columns.Include(column => column.Tasks)
            : columns;
    }

    private static ColumnDto ToDto(ColumnEntity column)
    {
        return new ColumnDto(
            column.Id,
            column.Title,
            column.Position,
            column.Tasks
                .Select(task => new TaskDto(
                    task.Id,
                    task.Title,
                    task.Description,
                    task.Priority,
                    task.CreationDate,
                    task.DeadLine))
                .ToList());
    }
}
