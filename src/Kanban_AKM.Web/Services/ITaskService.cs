using Kanban_AKM.Web.Models.DTOs.Tasks;

namespace Kanban_AKM.Web.Services;

public interface ITaskService
{
    Task<TaskDto?> GetTaskByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<bool> CreateAsync(
        TaskDto request,
        CancellationToken cancellationToken = default);
    Task<bool> MoveAsync(
        long id, MoveTaskDto request, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        long id,
        UpdateTaskDto request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        long id,
        CancellationToken cancellationToken = default);
}
