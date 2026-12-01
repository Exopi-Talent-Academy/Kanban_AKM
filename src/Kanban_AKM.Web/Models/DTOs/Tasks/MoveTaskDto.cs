namespace Kanban_AKM.Web.Models.DTOs.Tasks;

public sealed record MoveTaskDto(long TargetColumnId, int Priority);
