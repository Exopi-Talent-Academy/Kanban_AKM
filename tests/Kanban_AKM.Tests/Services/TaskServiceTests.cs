using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Models.Entities;
using Kanban_AKM.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Tests.Services;

[TestClass]
public class TaskServiceTests
{

    [TestMethod]
    public async Task GetTaskByIdAsync_NegativeId_ReturnsNull()
    {
        await using var context = CreateContext();
        var service = new TaskService(context);

        var result = await service.GetTaskByIdAsync(-1);

        Assert.IsNull(result);
    }

    private static KanbanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new KanbanDbContext(options);
    }
    [TestMethod]
    public async Task CreateAsync_ValidRequest_CreatesTaskInColumn()
    {
        await using var context = CreateContext();

        var column = new ColumnEntity { Id = 5, Title = "To do", Position = 1 };
        context.Columns.Add(column);
        await context.SaveChangesAsync();

        var service = new TaskService(context);
        var request = new CreateTaskDto(5, "Task", "Description of things to come", 0);

        var result = await service.CreateAsync(request);

        Assert.IsNotNull(result);
        Assert.AreEqual("Task", result.Title);
        Assert.AreEqual("Description of things to come", result.Description);
        Assert.AreEqual(0, result.Priority);
    }

    [TestMethod]
    public async Task CreateAsync_TrimsTitleAndAcceptsMaximumPriority()
    {
        await using var context = CreateContext();
        context.Columns.Add(new ColumnEntity { Id = 6, Title = "To do", Position = 0 });
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.CreateAsync(new CreateTaskDto(6, "  Trimmed task  ", null, 5));

        Assert.IsNotNull(result);
        Assert.AreEqual("Trimmed task", result.Title);
        Assert.AreEqual(5, result.Priority);
    }

    [TestMethod]
    public async Task CreateAsync_InvalidRequest_ReturnsNullWithoutPersisting()
    {
        await using var context = CreateContext();
        var service = new TaskService(context);

        Assert.IsNull(await service.CreateAsync(new CreateTaskDto(0, "Task", null, 0)));
        Assert.IsNull(await service.CreateAsync(new CreateTaskDto(1, "  ", null, 0)));
        Assert.IsNull(await service.CreateAsync(new CreateTaskDto(1, "Task", null, -1)));
        Assert.IsNull(await service.CreateAsync(new CreateTaskDto(1, "Task", null, 6)));

        Assert.AreEqual(0, await context.Tasks.CountAsync());
    }

    [TestMethod]
    public async Task CreateAsync_MissingColumn_ReturnsNullWithoutPersisting()
    {
        await using var context = CreateContext();
        var service = new TaskService(context);

        var result = await service.CreateAsync(new CreateTaskDto(99, "Task", null, 0));

        Assert.IsNull(result);
        Assert.AreEqual(0, await context.Tasks.CountAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingTask_ReturnsFalse()
    {
        await using var context = CreateContext();
        var service = new TaskService(context);
        var result = await service.DeleteAsync(1);
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteAsync_ExistingTask_RemovesTaskAndReturnsTrue()
    {
        await using var context = CreateContext();
        context.Tasks.Add(new TaskEntity { Id = 1, Title = "Task" });
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.DeleteAsync(1);

        Assert.IsTrue(result);
        Assert.IsNull(await context.Tasks.FindAsync(1L));
    }

    [TestMethod]
    public async Task GetTaskByIdAsync_MissingId_ReturnsNull()
    {
        await using var context = CreateContext();
        var service = new TaskService(context);

        var result = await service.GetTaskByIdAsync(42);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetTaskByIdAsync_ExistingId_ReturnsMappedDto()
    {
        var creationDate = new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var deadline = creationDate.AddDays(3);
        await using var context = CreateContext();
        context.Tasks.Add(new TaskEntity
        {
            Id = 7,
            Title = "Mapped task",
            Description = "Details",
            Priority = 3,
            CreationDate = creationDate,
            DeadLine = deadline
        });
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.GetTaskByIdAsync(7);

        Assert.IsNotNull(result);
        Assert.AreEqual(7, result.Id);
        Assert.AreEqual("Mapped task", result.Title);
        Assert.AreEqual("Details", result.Description);
        Assert.AreEqual(3, result.Priority);
        Assert.AreEqual(creationDate, result.CreationDate);
        Assert.AreEqual(deadline, result.Deadline);
    }

    [TestMethod]
    public async Task UpdateAsync_MissingTask_ReturnsFalseAndDoesNotSaveChanges()
    {
        await using var context = CreateContext();
        var service = new TaskService(context);
        var request = new UpdateTaskDto(1, "Updated", "Description", 1, null, null);

        var result = await service.UpdateAsync(1, request);

        Assert.IsFalse(result);
        Assert.IsNull(await context.Tasks.FindAsync(1L));
    }

    [TestMethod]
    public async Task UpdateAsync_WhitespaceTitle_ReturnsFalseAndLeavesTaskUnchanged()
    {
        var task = new TaskEntity { Id = 2, Title = "Original", Description = "Old" };
        await using var context = CreateContext();
        context.Tasks.Add(task);
        await context.SaveChangesAsync();
        var service = new TaskService(context);
        var request = new UpdateTaskDto(2, "  \t ", "New", null, null, null);

        var result = await service.UpdateAsync(2, request);

        Assert.IsFalse(result);
        Assert.AreEqual("Original", task.Title);
        Assert.AreEqual("Old", task.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_ValidRequest_TrimsTitleUpdatesDescriptionAndReturnsTrue()
    {
        var task = new TaskEntity { Id = 3, Title = "Original", Description = "Old" };
        await using var context = CreateContext();
        context.Tasks.Add(task);
        await context.SaveChangesAsync();
        var service = new TaskService(context);
        var request = new UpdateTaskDto(3, "  New title  ", "New description", null, null, null);

        var result = await service.UpdateAsync(3, request);

        Assert.IsTrue(result);
        Assert.AreEqual("New title", task.Title);
        Assert.AreEqual("New description", task.Description);
        var persisted = await context.Tasks.SingleAsync(item => item.Id == 3);
        Assert.AreEqual("New title", persisted.Title);
    }

    [TestMethod]
    public async Task UpdateAsync_InvalidPriority_ReturnsFalseAndLeavesTaskUnchanged()
    {
        var task = new TaskEntity { Id = 4, Title = "Original", Description = "Old", Priority = 2 };
        await using var context = CreateContext();
        context.Tasks.Add(task);
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        Assert.IsFalse(await service.UpdateAsync(4, new UpdateTaskDto(4, "Updated", "New", -1, null, null)));
        Assert.IsFalse(await service.UpdateAsync(4, new UpdateTaskDto(4, "Updated", "New", 6, null, null)));

        Assert.AreEqual("Original", task.Title);
        Assert.AreEqual("Old", task.Description);
        Assert.AreEqual(2, task.Priority);
    }

    [TestMethod]
    public async Task UpdateAsync_ValidPriority_UpdatesTaskPriority()
    {
        var task = new TaskEntity { Id = 5, Title = "Original", Priority = 1 };
        await using var context = CreateContext();
        context.Tasks.Add(task);
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.UpdateAsync(5, new UpdateTaskDto(5, "Updated", null, 4, null, null));

        Assert.IsTrue(result);
        Assert.AreEqual(4, task.Priority);
        Assert.AreEqual(4, (await context.Tasks.SingleAsync(item => item.Id == 5)).Priority);
    }

    [TestMethod]
    public async Task MoveAsync_InvalidArguments_ReturnsFalseWithoutChangingTasks()
    {
        var task = new TaskEntity { Id = 4, Title = "Task", Priority = 0 };
        var column = new ColumnEntity { Id = 1, Title = "Column", Position = 0, Tasks = [task] };
        await using var context = CreateContext();
        context.Columns.Add(column);
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.MoveAsync(0, new MoveTaskDto(1));

        Assert.IsFalse(result);
        Assert.AreEqual(1, column.Tasks.Count);
        Assert.AreEqual(0, column.Tasks[0].Priority);
    }

    [TestMethod]
    public async Task MoveAsync_SourceOrTargetMissing_ReturnsFalse()
    {
        await using var context = CreateContext();
        context.Columns.Add(new ColumnEntity { Id = 1, Title = "Target", Position = 0 });
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.MoveAsync(99, new MoveTaskDto(1));

        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task MoveAsync_SameColumn_MovesTaskToEndInPriorityOrder()
    {
        var last = new TaskEntity { Id = 10, Title = "Last", Priority = 0 };
        var moved = new TaskEntity { Id = 11, Title = "Moved", Priority = 1 };
        var first = new TaskEntity { Id = 12, Title = "First", Priority = 2 };
        var column = new ColumnEntity
        {
            Id = 2,
            Title = "Column",
            Position = 0,
            Tasks = [first, moved, last]
        };

        await using var context = CreateContext();
        context.Columns.Add(column);
        await context.SaveChangesAsync();

        var service = new TaskService(context);
        var result = await service.MoveAsync(11, new MoveTaskDto(2));

        Assert.IsTrue(result);

        Assert.AreEqual(10, column.Tasks[0].Id);
        Assert.AreEqual(12, column.Tasks[1].Id);
        Assert.AreEqual(11, column.Tasks[2].Id);

        Assert.AreEqual(0, column.Tasks[0].Priority);
        Assert.AreEqual(2, column.Tasks[1].Priority);
        Assert.AreEqual(1, column.Tasks[2].Priority);
    }

    [TestMethod]
    public async Task MoveAsync_DifferentColumns_MovesTaskAndClampsIndex()
    {
        var sourceTask = new TaskEntity { Id = 20, Title = "Move me", Priority = 0 };
        var sourceOther = new TaskEntity { Id = 21, Title = "Remain", Priority = 1 };
        var targetTask = new TaskEntity { Id = 22, Title = "Target", Priority = 0 };
        var source = new ColumnEntity { Id = 3, Title = "Source", Position = 0, Tasks = [sourceTask, sourceOther] };
        var target = new ColumnEntity { Id = 4, Title = "Target", Position = 1, Tasks = [targetTask] };
        await using var context = CreateContext();
        context.Columns.AddRange(source, target);
        await context.SaveChangesAsync();
        var service = new TaskService(context);

        var result = await service.MoveAsync(20, new MoveTaskDto(4));

        Assert.IsTrue(result);
        Assert.AreEqual(1, source.Tasks.Count);
        Assert.AreEqual(21, source.Tasks[0].Id);
        Assert.AreEqual(1, source.Tasks[0].Priority);
        Assert.AreEqual(2, target.Tasks.Count);
        Assert.AreEqual(22, target.Tasks[0].Id);
        Assert.AreEqual(20, target.Tasks[1].Id);
        Assert.AreEqual(0, target.Tasks[0].Priority);
        Assert.AreEqual(0, target.Tasks[1].Priority);
    }


}
