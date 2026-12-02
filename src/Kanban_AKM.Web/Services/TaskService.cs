using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Web.Services
{
    public class TaskService(KanbanDbContext dbContext) : ITaskService
    {
        public async Task<TaskDto?> CreateAsync(CreateTaskDto request, CancellationToken cancellationToken = default)
        {
            if (request.TargetColumnId <= 0 || string.IsNullOrWhiteSpace(request.Title) || request.Priority is < 0 or > 5) 
                { return null; }

            var column = await dbContext.Columns.Include(column => column.Tasks).SingleOrDefaultAsync(column => column.Id == request.TargetColumnId, cancellationToken);

            if (column is null) 
                { return null; }
            var task = new TaskEntity
            {
                Title = request.Title.Trim(),
                Description = request.Description,
                Priority = request.Priority,
                CreationDate = DateTime.UtcNow
            };

            // EF relationship fixup sets the existing shadow FK.
            column.Tasks.Add(task);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new TaskDto(task.Id, task.Title, task.Description, task.Priority, task.CreationDate, task.DeadLine);
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var task = await dbContext.Tasks.SingleOrDefaultAsync(task => task.Id == id, cancellationToken);
            if (task is null) { return false; }

            dbContext.Tasks.Remove(task);
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<TaskDto?> GetTaskByIdAsync(long Id, CancellationToken cancellationToken = default)
        {
            if (Id < 0) return null;
            var task = await dbContext.Tasks.SingleOrDefaultAsync(task =>  task.Id == Id, cancellationToken);
            if (task == null) { return null; }

            return new TaskDto(
                Id: task.Id,
                Title: task.Title,
                Description: task.Description,
                Priority: task.Priority,
                CreationDate: task.CreationDate,
                Deadline: task.DeadLine);
        }
        public async Task<bool> UpdateAsync(long id, UpdateTaskDto request, CancellationToken cancellationToken = default)
        {
            var task = await dbContext.Tasks.SingleOrDefaultAsync(task => task.Id == id, cancellationToken);

            if (task is null || string.IsNullOrWhiteSpace(request.Title))
            {
                return false;
            }

            if (request.Priority is < 0 or > 5) 
                { return false; }

            task.Title = request.Title.Trim();
            task.Description = request.Description;

            if (request.Priority.HasValue) 
                { task.Priority = request.Priority.Value; }

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> MoveAsync(long id, MoveTaskDto request, CancellationToken cancellationToken = default)
        {
            if (id <= 0 || request.TargetColumnId <= 0)
            {
                return false;
            }

            var sourceColumn = await dbContext.Columns.Include(column => column.Tasks).FirstOrDefaultAsync(column => column.Tasks.Any(task => task.Id == id), cancellationToken);
            var targetColumn = await dbContext.Columns.Include(column => column.Tasks).FirstOrDefaultAsync(column => column.Id == request.TargetColumnId, cancellationToken);
            if (sourceColumn is null || targetColumn is null)
            { return false; }

            sourceColumn.Tasks.Sort((first, second) => first.Priority.CompareTo(second.Priority));
            if (sourceColumn.Id != targetColumn.Id)
            {
                targetColumn.Tasks.Sort((first, second) => first.Priority.CompareTo(second.Priority));
            }

            var taskToMove = sourceColumn.Tasks.SingleOrDefault(task => task.Id == id);
            if (taskToMove is null)
            { return false; }

            sourceColumn.Tasks.Remove(taskToMove);
            targetColumn.Tasks.Add(taskToMove);

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
