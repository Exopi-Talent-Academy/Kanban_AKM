using Kanban_AKM.Web.Models.Entities;

namespace Kanban_AKM.Tests.Builders;

public sealed class ColumnBuilder
{
    private long _id = 1;
    private string _title = "Test Column";
    private int _position = 1;
    private readonly List<TaskEntity> _tasks = [];

    public ColumnBuilder WithId(long id)
    {
        _id = id;
        return this;
    }

    public ColumnBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public ColumnBuilder AtPosition(int position)
    {
        _position = position;
        return this;
    }

    public ColumnBuilder AddTask(TaskEntity task)
    {
        _tasks.Add(task);
        return this;
    }

    public ColumnBuilder WithTasks(IEnumerable<TaskEntity> tasks)
    {
        _tasks.Clear();
        _tasks.AddRange(tasks);
        return this;
    }

    public ColumnEntity Build()
    {
        return new ColumnEntity
        {
            Id = _id,
            Title = _title,
            Position = _position,
            Tasks = [.. _tasks]
        };
    }
}
