using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Models.Entities;
using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kanban_AKM.Tests.Data;

[TestClass]
[DoNotParallelize]
public class PostgreSqlDatabaseTests
{
    private static PostgreSqlContainer? _container;
    private static string? _skipReason;

    [ClassInitialize]
    public static async Task InitializeAsync(TestContext _)
    {
        try
        {
            _container = new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .WithDatabase("kanban_tests")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();

            await _container.StartAsync();

            await using var context = CreateContext();
            await context.Database.MigrateAsync();
        }
        catch (DockerUnavailableException exception)
        {
            _skipReason = $"Docker is unavailable: {exception.Message}";
        }
    }

    [ClassCleanup]
    public static async Task CleanupAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
    }

    [TestMethod]
    public async Task MigrationsCreateExpectedSchema()
    {
        RequireDocker();
        await using var context = CreateContext();

        Assert.IsTrue(await context.Database.CanConnectAsync());
        await using var connection = context.Database.GetDbConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name IN ('Users', 'Boards', 'Columns', 'Tasks')";

        Assert.AreEqual(4L, Convert.ToInt64(await command.ExecuteScalarAsync()));
    }

    [TestMethod]
    public async Task DeletingBoard_CascadesToColumnsAndTasks()
    {
        RequireDocker();
        await using var context = CreateContext();
        await ClearDatabaseAsync(context);

        var user = new UserEntity();
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var board = new BoardEntity
        {
            Title = "Relational board",
            OwnerId = user.Id,
            Columns =
            [
                new ColumnEntity
                {
                    Title = "To do",
                    Position = 0,
                    Tasks = [new TaskEntity { Title = "Task" }]
                }
            ]
        };
        context.Boards.Add(board);
        await context.SaveChangesAsync();

        context.Boards.Remove(board);
        await context.SaveChangesAsync();

        Assert.AreEqual(0, await context.Boards.CountAsync());
        Assert.AreEqual(0, await context.Columns.CountAsync());
        Assert.AreEqual(0, await context.Tasks.CountAsync());
        Assert.AreEqual(1, await context.Users.CountAsync());
    }

    [TestMethod]
    public async Task SavingBoardWithMissingOwner_ThrowsForeignKeyViolation()
    {
        RequireDocker();
        await using var context = CreateContext();
        await ClearDatabaseAsync(context);
        context.Boards.Add(new BoardEntity { Title = "Invalid board", OwnerId = 9999 });

        await Assert.ThrowsExactlyAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    private static KanbanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseNpgsql(_container!.GetConnectionString())
            .Options;

        return new KanbanDbContext(options);
    }

    private static async Task ClearDatabaseAsync(KanbanDbContext context)
    {
        await context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Tasks\", \"Columns\", \"Boards\", \"Users\" RESTART IDENTITY CASCADE");
    }

    private static void RequireDocker()
    {
        if (_skipReason is not null)
        {
            Assert.Inconclusive(_skipReason);
        }
    }
}
