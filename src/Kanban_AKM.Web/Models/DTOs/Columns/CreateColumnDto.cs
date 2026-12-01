namespace Kanban_AKM.Web.Models.DTOs.Columns;

public sealed record CreateColumnDto(
    long Id,
    string Title,
    int Position);
