using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Tests.Data;

[TestClass]
public class KanbanDbContextTests
{
    [TestMethod]
    public void DbSets_ExposeAllKanbanEntities()
    {
        using var context = CreateContext();

        Assert.IsNotNull(context.Users);
        Assert.IsNotNull(context.Boards);
        Assert.IsNotNull(context.Columns);
        Assert.IsNotNull(context.Tasks);
    }

    [TestMethod]
    public void Model_ConfiguresExpectedRelationshipsAndCascadeDelete()
    {
        using var context = CreateContext();
        var model = context.Model;
        var userType = model.FindEntityType(typeof(UserEntity));
        var boardType = model.FindEntityType(typeof(BoardEntity));
        var columnType = model.FindEntityType(typeof(ColumnEntity));
        var taskType = model.FindEntityType(typeof(TaskEntity));

        Assert.IsNotNull(userType);
        Assert.IsNotNull(boardType);
        Assert.IsNotNull(columnType);
        Assert.IsNotNull(taskType);

        var boardOwnerForeignKey = boardType!.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(UserEntity));
        Assert.AreEqual(nameof(BoardEntity.OwnerId), boardOwnerForeignKey.Properties.Single().Name);
        Assert.AreEqual(typeof(UserEntity), boardOwnerForeignKey.PrincipalEntityType.ClrType);

        var boardColumnsForeignKey = columnType!.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(BoardEntity));
        Assert.AreEqual(DeleteBehavior.Cascade, boardColumnsForeignKey.DeleteBehavior);

        var columnTasksForeignKey = taskType!.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(ColumnEntity));
        Assert.AreEqual(DeleteBehavior.Cascade, columnTasksForeignKey.DeleteBehavior);
    }

    [TestMethod]
    public async Task SaveAndReload_NestedBoardGraph_PreservesRelationships()
    {
        await using var context = CreateContext();
        var user = new UserEntity();
        var board = new BoardEntity
        {
            Title = "Project board",
            Description = "Board description",
            OwnerId = user.Id,
            Columns =
            [
                new ColumnEntity
                {
                    Title = "To do",
                    Position = 1,
                    Tasks =
                    [
                        new TaskEntity
                        {
                            Title = "First task",
                            Description = "Task description",
                            Priority = 2,
                            CreationDate = new DateTime(2025, 1, 1)
                        }
                    ]
                }
            ]
        };
        user.Boards.Add(board);
        context.Users.Add(user);

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var reloadedBoard = await context.Boards
            .Include(item => item.Columns)
            .ThenInclude(item => item.Tasks)
            .SingleAsync();

        Assert.AreEqual("Project board", reloadedBoard.Title);
        Assert.AreEqual(user.Id, reloadedBoard.OwnerId);
        Assert.AreEqual(1, reloadedBoard.Columns.Count);
        Assert.AreEqual("To do", reloadedBoard.Columns[0].Title);
        Assert.AreEqual(1, reloadedBoard.Columns[0].Tasks.Count);
        Assert.AreEqual("First task", reloadedBoard.Columns[0].Tasks[0].Title);
    }

    private static KanbanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new KanbanDbContext(options);
    }
}
