using Kanban_AKM.Web.Models.Entities;

namespace Kanban_AKM.Tests.Builders;

public sealed class BoardBuilder
{
    private long _id = 1;
    private string _title = "Test Board";
    private string? _description = "Board created for testing.";
    private long _ownerId = 1;
    private readonly List<ColumnEntity> _columns = [];

    public BoardBuilder WithId(long id)
    {
        _id = id;
        return this;
    }

    public BoardBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public BoardBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public BoardBuilder OwnedBy(long ownerId)
    {
        _ownerId = ownerId;
        return this;
    }

    public BoardBuilder AddColumn(ColumnEntity column)
    {
        _columns.Add(column);
        return this;
    }

    public BoardBuilder WithColumns(IEnumerable<ColumnEntity> columns)
    {
        _columns.Clear();
        _columns.AddRange(columns);
        return this;
    }

    public BoardEntity Build()
    {
        return new BoardEntity
        {
            Id = _id,
            Title = _title,
            Description = _description,
            OwnerId = _ownerId,
            Columns = [.. _columns]
        };
    }
}
