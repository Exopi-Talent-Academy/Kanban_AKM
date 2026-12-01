using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Web.Services
{
    public class TaskService(KanbanDbContext dbContext) : ITaskService
    {
        public async Task<TaskDto> CreateAsync(CreateTaskDto request, CancellationToken cancellationToken = default)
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
            throw new NotImplementedException();
        }
    }
}
