using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Boards;
using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection;

namespace Kanban_AKM.Web.Services;

public class BoardService(KanbanDbContext dbContext) : IBoardService
{
    public async Task<bool> CreateAsync(CreateBoardDto request, CancellationToken cancellationToken)
    {
        if (request == null) { return false; }
        if (string.IsNullOrWhiteSpace(request.Title)) { return false; }
        var title = request.Title.TrimEnd(' ');
        title = request.Title.TrimStart(' ');

        if (title.Length > 21 || title.Length < 1) { return false; }

        var titleExists = await dbContext.Boards
            .AnyAsync(boards => boards.Title == title, cancellationToken);

        if (titleExists) { return false; }

        var boardEntity = new BoardEntity
        {
            Title = title,
            Description = request.Description,
            OwnerId = request.UserId
        };

        dbContext.Boards.Add(boardEntity);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    
    }

    public async Task<bool> DeleteAsync(DeleteBoardDto request, CancellationToken cancellationToken)
    {
        if (request == null) { return false; }

        if (request.Id <= 0 || request.UserId <= 0)
        {
            return false;
        }

        var board = await dbContext.Boards
        .SingleOrDefaultAsync(
            board => board.Id == request.Id &&
                     board.OwnerId == request.UserId,
            cancellationToken);

        if (board is null)
        {
            return false;
        }

        dbContext.Boards.Remove(board);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<BoardDto?> GetBoardByIdAsync(long id, CancellationToken cancellationToken)
    {
        if ( id < 1 ) { return null; }

        var boardEntity = await dbContext.Boards.AsNoTracking().Include(board => board.Columns).ThenInclude(column => column.Tasks).FirstOrDefaultAsync(board => board.Id == id, cancellationToken);
        if (boardEntity is null)
        {
            return null;
        }

        var columns = new List<ColumnDto>();

        foreach (var column in boardEntity.Columns.OrderBy(column => column.Position))
        {
            var tasks = new List<TaskDto>();
            foreach (var task in column.Tasks.OrderByDescending(task => task.Priority))
            {
                tasks.Add(new TaskDto(
                    task.Id,
                    task.Title,
                    task.Description,
                    task.Priority,
                    task.CreationDate,
                    task.DeadLine));
            }

            columns.Add(new ColumnDto(
                column.Id,
                column.Title,
                column.Position,
                tasks));
        }
        return new BoardDto(
            boardEntity.Id,
            boardEntity.Title,
            boardEntity.Description,
            columns);
    }

    public async Task<bool> UpdateAsync(long Id, UpdateBoardDto request, CancellationToken cancellationToken)
    {
        if ( request == null ) { return false; }
        
        var changeTitle = !string.IsNullOrWhiteSpace(request.Title);
        var changeDescription = !string.IsNullOrWhiteSpace(request.Description);
        var columns = request.Columns.ToList();
        
        if ( !changeTitle  && !changeDescription && columns.Count == 0) { return false; }


        var boardEntity = await dbContext.Boards.SingleOrDefaultAsync(board => board.Id == Id, cancellationToken);
        if (boardEntity == null ) { return false; }

        if (changeTitle && request.Title != null) boardEntity.Title = request.Title;
        if (changeDescription && request.Description != null) boardEntity.Description = request.Description;

        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}

