namespace Kanban_AKM.Web.Models.DTOs.Columns;

public sealed record MoveColumnDto(
    long Id,
    long TargetColumnId
    );
