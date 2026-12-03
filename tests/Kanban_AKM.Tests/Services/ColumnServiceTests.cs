using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Models.Entities;
using Kanban_AKM.Web.Services;
using Microsoft.EntityFrameworkCore;


namespace Kanban_AKM.Tests.Services;

[TestClass]
public class ColumnServiceTests
{

    [TestMethod]
    public async Task CreateAsync_ExistingBoard_TrimsTitleAndPersistsColumn()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Id = 1, Title = "Board" });
        await context.SaveChangesAsync();
        var service = new ColumnService(context);

        var result = await service.CreateAsync(1, new CreateColumnDto("  Backlog  ", 3));

        Assert.AreEqual("Backlog", result.Title);
        Assert.AreEqual(3, result.Position);
        Assert.AreEqual(1, await context.Columns.CountAsync());
    }

    [TestMethod]
    public async Task CreateAsync_NullRequest_ThrowsAndDoesNotPersist()
    {
        await using var context = CreateContext();
        var service = new ColumnService(context);

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => service.CreateAsync(1, null!));

        Assert.AreEqual(0, await context.Columns.CountAsync());
    }

    [TestMethod]
    public async Task CreateAsync_WhitespaceTitle_ThrowsAndDoesNotPersist()
    {
        await using var context = CreateContext();
        var service = new ColumnService(context);

        var exception = await Assert.ThrowsExactlyAsync<ArgumentException>(() => service.CreateAsync(1, new CreateColumnDto("  ", 1)));

        Assert.AreEqual("request", exception.ParamName);
        Assert.AreEqual(0, await context.Columns.CountAsync());
    }

    [TestMethod]
    public async Task CreateAsync_MissingBoard_ThrowsNotFound()
    {
        await using var context = CreateContext();
        var service = new ColumnService(context);

        var exception = await Assert.ThrowsExactlyAsync<KeyNotFoundException>(() => service.CreateAsync(42, new CreateColumnDto("New", 0)));

        StringAssert.Contains(exception.Message, "Board 42 was not found");
        Assert.AreEqual(0, await context.Columns.CountAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_MissingColumn_ReturnsNotFound()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1);
        var result = await new ColumnService(context).DeleteAsync(1, 99);
        Assert.AreEqual(ColumnDeleteResult.NotFound, result);
    }

    [TestMethod]
    public async Task DeleteAsync_ColumnWithTasks_ReturnsContainsTasksAndKeepsColumn()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1, new ColumnEntity { Id = 2, Title = "Doing", Position = 0, Tasks = [new TaskEntity { Id = 7, Title = "Task" }] });

        var result = await new ColumnService(context).DeleteAsync(1, 2);

        Assert.AreEqual(ColumnDeleteResult.ContainsTasks, result);
        Assert.IsNotNull(await context.Columns.FindAsync(2L));
    }

    [TestMethod]
    public async Task DeleteAsync_EmptyColumn_RemovesAndReturnsDeleted()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1, new ColumnEntity { Id = 2, Title = "Doing", Position = 0 });

        var result = await new ColumnService(context).DeleteAsync(1, 2);

        Assert.AreEqual(ColumnDeleteResult.Deleted, result);
        Assert.IsNull(await context.Columns.FindAsync(2L));
    }

    [TestMethod]
    public async Task GetColumnByIdAsync_ExistingColumn_ReturnsDtoWithTasks()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1, new ColumnEntity { Id = 2, Title = "Doing", Position = 1, Tasks = [new TaskEntity { Id = 7, Title = "Task" }] });

        var result = await new ColumnService(context).GetColumnByIdAsync(1, 2);

        Assert.IsNotNull(result);
        Assert.AreEqual("Doing", result.Title);
        Assert.AreEqual(1, result.Position);
        Assert.AreEqual(1, result.Tasks.Count);
    }

    [TestMethod]
    public async Task GetColumnByIdAsync_MissingColumn_ReturnsNull()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1);
        var result = await new ColumnService(context).GetColumnByIdAsync(1, 2);
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task OperationsForDifferentBoard_DoNotFindColumn()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1, new ColumnEntity { Id = 2, Title = "Private", Position = 0 });
        var service = new ColumnService(context);

        Assert.IsNull(await service.GetColumnByIdAsync(2, 2));
        Assert.IsNull(await service.UpdateAsync(2, 2, new UpdateColumnDto("Changed")));
        Assert.AreEqual(ColumnDeleteResult.NotFound, await service.DeleteAsync(2, 2));

        Assert.AreEqual("Private", (await context.Columns.FindAsync(2L))!.Title);
    }

    [TestMethod]
    public async Task MoveAsync_NullRequest_Throws()
    {
        await using var context = CreateContext();
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => new ColumnService(context).MoveAsync(1, 1, null!));
    }

    [TestMethod]
    public async Task MoveAsync_InvalidTargetOrColumn_ReturnsNullAndDoesNotSave()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1,
            new ColumnEntity { Id = 1, Title = "A", Position = 0 },
            new ColumnEntity { Id = 2, Title = "B", Position = 1 });
        var service = new ColumnService(context);

        Assert.IsNull(await service.MoveAsync(1, 99, new MoveColumnDto(0)));
        Assert.IsNull(await service.MoveAsync(1, 1, new MoveColumnDto(-1)));
        Assert.IsNull(await service.MoveAsync(1, 1, new MoveColumnDto(2)));
        Assert.AreEqual(0, (await context.Columns.OrderBy(column => column.Id).ToListAsync())[0].Position);
    }

    [TestMethod]
    public async Task MoveAsync_ValidTarget_ReordersAndRenumbersColumns()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1,
            new ColumnEntity { Id = 1, Title = "A", Position = 0 },
            new ColumnEntity { Id = 2, Title = "B", Position = 1 },
            new ColumnEntity { Id = 3, Title = "C", Position = 2 });

        var result = await new ColumnService(context).MoveAsync(1, 3, new MoveColumnDto(0));
        var columns = await context.Columns.OrderBy(column => column.Position).ToListAsync();

        Assert.IsNotNull(result);
        Assert.AreEqual("C", result.Title);
        CollectionAssert.AreEqual(new long[] { 3, 1, 2 }, columns.Select(column => column.Id).ToArray());
        CollectionAssert.AreEqual(new[] { 0, 1, 2 }, columns.Select(column => column.Position).ToArray());
    }

    [TestMethod]
    public async Task UpdateAsync_NullRequest_Throws()
    {
        await using var context = CreateContext();
        await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => new ColumnService(context).UpdateAsync(1, 1, null!));
    }

    [TestMethod]
    public async Task UpdateAsync_WhitespaceTitle_Throws()
    {
        await using var context = CreateContext();
        await Assert.ThrowsExactlyAsync<ArgumentException>(() => new ColumnService(context).UpdateAsync(1, 1, new UpdateColumnDto(" ")));
    }

    [TestMethod]
    public async Task UpdateAsync_MissingColumn_ReturnsNull()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1);
        Assert.IsNull(await new ColumnService(context).UpdateAsync(1, 9, new UpdateColumnDto("Updated")));
    }

    [TestMethod]
    public async Task UpdateAsync_ExistingColumn_TrimsAndPersistsTitle()
    {
        await using var context = CreateContext();
        await SeedBoardAsync(context, 1, new ColumnEntity { Id = 2, Title = "Old", Position = 0 });

        var result = await new ColumnService(context).UpdateAsync(1, 2, new UpdateColumnDto("  Updated  "));

        Assert.IsNotNull(result);
        Assert.AreEqual("Updated", result.Title);
        Assert.AreEqual("Updated", (await context.Columns.FindAsync(2L))!.Title);
    }

    private static async Task SeedBoardAsync(KanbanDbContext context, long id, params ColumnEntity[] columns)
    {
        context.Boards.Add(new BoardEntity { Id = id, Title = "Board", Columns = [.. columns] });
        await context.SaveChangesAsync();
    }

    private static KanbanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new KanbanDbContext(options);
    }
}
