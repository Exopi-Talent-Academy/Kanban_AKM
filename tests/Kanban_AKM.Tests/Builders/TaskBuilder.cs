using Kanban_AKM.Web.Models.Entities;

namespace Kanban_AKM.Tests.Builders;

public sealed class TaskBuilder
{
    private long _id = 1;
    private string _title = "Test Task";
    private string? _description = "Task created for testing.";
    private int _priority;
    private DateTime _creationDate = DateTime.UtcNow;
    private DateTime? _deadline;

    public TaskBuilder WithId(long id)
    {
        _id = id;
        return this;
    }

    public TaskBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public TaskBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public TaskBuilder WithPriority(int priority)
    {
        _priority = priority;
        return this;
    }

    public TaskBuilder CreatedAt(DateTime creationDate)
    {
        _creationDate = creationDate;
        return this;
    }

    public TaskBuilder DueOn(DateTime? deadline)
    {
        _deadline = deadline;
        return this;
    }

    public TaskEntity Build()
    {
        return new TaskEntity
        {
            Id = _id,
            Title = _title,
            Description = _description,
            Priority = _priority,
            CreationDate = _creationDate,
            DeadLine = _deadline
        };
    }
}
