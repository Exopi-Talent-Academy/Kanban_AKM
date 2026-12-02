namespace Kanban_AKM.Web.Models.DTOs.Tasks;

public sealed record CreateTaskDto(long TargetColumnId, string Title, string? Description, int Priority);
