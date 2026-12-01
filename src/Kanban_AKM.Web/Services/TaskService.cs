using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Web.Services
{
    public class TaskService(KanbanDbContext dbContext) : ITaskService
    {
        public async Task<bool> CreateAsync(TaskDto request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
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

            task.Title = request.Title.Trim();
            task.Description = request.Description;

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> MoveAsync(long id, MoveTaskDto request, CancellationToken cancellationToken = default)
        {
            if (id <= 0 || request.TargetColumnId <= 0 || request.Priority < 0)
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
            var index = Math.Clamp(request.Priority, 0, targetColumn.Tasks.Count);
            targetColumn.Tasks.Insert(index, taskToMove);

            for (var priority = 0; priority < sourceColumn.Tasks.Count; priority++)
            {
                sourceColumn.Tasks[priority].Priority = priority;
            }

            if (sourceColumn.Id != targetColumn.Id)
            {
                for (var priority = 0; priority < targetColumn.Tasks.Count; priority++)
                {
                    targetColumn.Tasks[priority].Priority = priority;
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
