using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.DTOs.Boards;
using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Models.Entities;
using Kanban_AKM.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Tests.Services;

[TestClass]
public class BoardServiceTests
{

    [TestMethod]
    public async Task CreateAsync_ValidRequest_AddsBoardAndReturnsTrue()
    {
        await using var context = CreateContext();
        var service = new BoardService(context);
        var request = new CreateBoardDto("  New board  ", "Description", 7, []);

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.IsTrue(result);
        var board = await context.Boards.SingleAsync();
        Assert.AreEqual("New board  ", board.Title);
        Assert.AreEqual("Description", board.Description);
        Assert.AreEqual(7L, board.OwnerId);
    }

    [TestMethod]
    public async Task CreateAsync_NullOrInvalidRequest_ReturnsFalseWithoutAdding()
    {
        await using var context = CreateContext();
        var service = new BoardService(context);

        Assert.IsFalse(await service.CreateAsync(null!, CancellationToken.None));
        Assert.IsFalse(await service.CreateAsync(new CreateBoardDto("   ", null, 1, []), CancellationToken.None));
        Assert.IsFalse(await service.CreateAsync(new CreateBoardDto(new string('x', 22), null, 1, []), CancellationToken.None));
        Assert.AreEqual(0, await context.Boards.CountAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_DifferentOwner_ReturnsFalseAndKeepsBoard()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Id = 6, Title = "Owned board", OwnerId = 1 });
        await context.SaveChangesAsync();

        var result = await new BoardService(context)
            .DeleteAsync(new DeleteBoardDto(6, 2), CancellationToken.None);

        Assert.IsFalse(result);
        Assert.IsNotNull(await context.Boards.FindAsync(6L));
    }

    [TestMethod]
    public async Task CreateAsync_DuplicateTitle_ReturnsFalseWithoutAdding()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Title = "Existing", OwnerId = 1 });
        await context.SaveChangesAsync();
        var service = new BoardService(context);

        var result = await service.CreateAsync(new CreateBoardDto("Existing", null, 2, []), CancellationToken.None);

        Assert.IsFalse(result);
        Assert.AreEqual(1, await context.Boards.CountAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_NullMissingAndExistingRequest_ReturnExpectedResults()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Id = 5, Title = "Delete me", OwnerId = 1 });
        await context.SaveChangesAsync();
        var service = new BoardService(context);

        Assert.IsFalse(await service.DeleteAsync(null!, CancellationToken.None));
        Assert.IsFalse(await service.DeleteAsync(new DeleteBoardDto(99, 1), CancellationToken.None));
        Assert.IsTrue(await service.DeleteAsync(new DeleteBoardDto(5, 1), CancellationToken.None));
        Assert.IsFalse(await context.Boards.AnyAsync());
    }

    [TestMethod]
    public async Task DeleteAsync_NullOrMissingRequest_ReturnsFalse()
    {
        await using var context = CreateContext();
        var service = new BoardService(context);

        Assert.IsFalse(await service.DeleteAsync(null!, CancellationToken.None));
        Assert.IsFalse(await service.DeleteAsync(new DeleteBoardDto(99, 1), CancellationToken.None));
        Assert.AreEqual(0, await context.Boards.CountAsync());
    }

    [TestMethod]
    public async Task GetBoardByIdAsync_InvalidAndMissingId_ReturnsNull()

    {
        await using var context = CreateContext();
        var service = new BoardService(context);

        Assert.IsNull(await service.GetBoardByIdAsync(0, CancellationToken.None));
        Assert.IsNull(await service.GetBoardByIdAsync(42, CancellationToken.None));
    }

    [TestMethod]
    public async Task GetBoardByIdAsync_ExistingBoard_ReturnsOrderedNestedDtos()
    {
        await using var context = CreateContext();
        var creationDate = new DateTime(2024, 1, 2);
        var board = new BoardEntity
        {
            Id = 10,
            Title = "Project",
            Description = "Details",
            OwnerId = 3,
            Columns =
            [
                new ColumnEntity
                {
                    Id = 2, Title = "Later", Position = 2,
                    Tasks = [new TaskEntity { Id = 21, Title = "Low", Description = "L", Priority = 2, CreationDate = creationDate, DeadLine = null }]
                },
                new ColumnEntity
                {
                    Id = 1, Title = "First", Position = 1,
                    Tasks =
                    [
                        new TaskEntity { Id = 12, Title = "Second", Description = null, Priority = 2, CreationDate = creationDate.AddDays(1), DeadLine = creationDate.AddDays(3) },
                        new TaskEntity { Id = 11, Title = "First task", Description = "T", Priority = 3, CreationDate = creationDate, DeadLine = null }
                    ]
                }
            ]
        };
        context.Boards.Add(board);
        await context.SaveChangesAsync();
        var service = new BoardService(context);

        var result = await service.GetBoardByIdAsync(10, CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual("Project", result.Title);
        Assert.AreEqual(2, result.Columns.Count);
        Assert.AreEqual("First", result.Columns[0].Title);
        Assert.AreEqual("Later", result.Columns[1].Title);
        Assert.AreEqual("First task", result.Columns[0].Tasks[0].Title);
        Assert.AreEqual("Second", result.Columns[0].Tasks[1].Title);
        Assert.AreEqual(creationDate.AddDays(3), result.Columns[0].Tasks[1].Deadline);
    }

    [TestMethod]
    public async Task UpdateAsync_NullEmptyAndMissingBoard_ReturnFalse()
    {
        await using var context = CreateContext();
        var service = new BoardService(context);

        Assert.IsFalse(await service.UpdateAsync(1, null!, CancellationToken.None));
        Assert.IsFalse(await service.UpdateAsync(1, new UpdateBoardDto(1, "", " ", []), CancellationToken.None));
        Assert.IsFalse(await service.UpdateAsync(1, new UpdateBoardDto(1, "New", null, []), CancellationToken.None));
        Assert.IsFalse(await service.UpdateAsync(1, new UpdateBoardDto(1, null, "Description", []), CancellationToken.None));
    }

    [TestMethod]
    public async Task UpdateAsync_TitleAndDescriptionChanges_PersistsAndReturnsTrue()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Id = 8, Title = "Old", Description = "Old description", OwnerId = 1 });
        await context.SaveChangesAsync();
        var service = new BoardService(context);

        var result = await service.UpdateAsync(8, new UpdateBoardDto(8, "New", "New description", []), CancellationToken.None);

        Assert.IsTrue(result);
        var updated = await context.Boards.SingleAsync(board => board.Id == 8);
        Assert.AreEqual("New", updated.Title);
        Assert.AreEqual("New description", updated.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_TitleOnlyAndDescriptionOnly_PreserveOtherValue()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Id = 10, Title = "Original", Description = "Original description" });
        await context.SaveChangesAsync();
        var service = new BoardService(context);

        Assert.IsTrue(await service.UpdateAsync(10, new UpdateBoardDto(10, "New title", null, []), CancellationToken.None));
        Assert.IsTrue(await service.UpdateAsync(10, new UpdateBoardDto(10, null, "New description", []), CancellationToken.None));

        var updated = await context.Boards.SingleAsync(board => board.Id == 10);
        Assert.AreEqual("New title", updated.Title);
        Assert.AreEqual("New description", updated.Description);
    }

    [TestMethod]
    public async Task UpdateAsync_NonEmptyColumnsRequest_UpdatesExistingBoard()
    {
        await using var context = CreateContext();
        context.Boards.Add(new BoardEntity { Id = 9, Title = "Title", OwnerId = 1 });
        await context.SaveChangesAsync();
        var service = new BoardService(context);
        var columns = new[] { new ColumnDto(1, "Column", 1, []) };

        var result = await service.UpdateAsync(9, new UpdateBoardDto(9, null, null, columns), CancellationToken.None);

        Assert.IsTrue(result);
        Assert.AreEqual("Title", (await context.Boards.SingleAsync()).Title);
    }

    private static KanbanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new KanbanDbContext(options);
    }
}
