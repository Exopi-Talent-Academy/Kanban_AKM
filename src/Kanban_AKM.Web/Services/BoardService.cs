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



        dbContext.Remove(request.Id);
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

        var columns = boardEntity.Columns
            .OrderBy(column => column.Position)
            .Select(column => new ColumnDto(
                column.Id,
                column.Title,
                column.Position,
                column.Tasks
                    .OrderBy(task => task.Priority)
                    .Select(task => new TaskDto(
                        task.Id,
                        task.Title,
                        task.Description,
                        task.Priority,
                        task.CreationDate,
                        task.DeadLine)
                    )
                    .ToList())
            )
            .ToList();


        return new BoardDto(
            boardEntity.Id,
            boardEntity.Title,
            boardEntity.Description,
            columns);
    }

    public async Task<bool> UpdateAsync(UpdateBoardDto request, CancellationToken cancellationToken)
    {
        if ( request == null ) { return false; }
        var changeTitle = !string.IsNullOrWhiteSpace(request.Title);
        var changeDescription = !string.IsNullOrWhiteSpace(request.Description);
        


        //var boardEntity = await dbContext.Boards.FirstAsync(board => board.Id == id, cancellationToken);


        return true;
    }
}

