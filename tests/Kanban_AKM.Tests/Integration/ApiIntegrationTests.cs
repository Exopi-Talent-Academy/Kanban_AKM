using System.Net;
using System.Net.Http.Json;
using Kanban_AKM.Web.Models.DTOs.Boards;
using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Tests.Integration;

[TestClass]
[DoNotParallelize]
public class ApiIntegrationTests
{
    private static PostgreSqlWebApplicationFactory _factory = null!;
    private static HttpClient _client = null!;

    [ClassInitialize]
    public static async Task InitializeAsync(TestContext _)
    {
        _factory = new PostgreSqlWebApplicationFactory();
        await _factory.InitializeAsync();
        _client = _factory.CreateClient();
    }

    [ClassCleanup]
    public static void Cleanup()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public async Task HomeIndex_ReturnsSuccessThroughHttpPipeline()
    {
        RequireDatabase();
        var response = await _client.GetAsync("/");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        StringAssert.Contains(await response.Content.ReadAsStringAsync(), "Kanban");
    }

    [TestMethod]
    public async Task GetBoard_ReturnsPersistedNestedBoardThroughHttpPipeline()
    {
        RequireDatabase();
        await _factory.ResetDatabaseAsync();
        var board = await SeedBoardAsync(
            new BoardEntity
            {
                Title = "Integration board",
                Columns =
                [
                    new ColumnEntity
                    {
                        Title = "To do",
                        Position = 0,
                        Tasks = [new TaskEntity { Title = "Integration task", Priority = 1 }]
                    }
                ]
            });

        var response = await _client.GetAsync($"/api/boards/{board.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<BoardDto>();
        Assert.IsNotNull(result);
        Assert.AreEqual("Integration board", result.Title);
        Assert.AreEqual("To do", result.Columns.Single().Title);
        Assert.AreEqual("Integration task", result.Columns.Single().Tasks.Single().Title);
    }

    [TestMethod]
    public async Task CreateColumn_ReturnsCreatedColumnAndPersistsIt()
    {
        RequireDatabase();
        await _factory.ResetDatabaseAsync();
        var board = await SeedBoardAsync(new BoardEntity { Title = "Column board" });

        var response = await _client.PostAsJsonAsync(
            $"/api/boards/{board.Id}/columns",
            new CreateColumnDto("Backlog", 0));

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ColumnDto>();
        Assert.IsNotNull(result);
        Assert.AreEqual("Backlog", result.Title);

        await using var context = _factory.CreateContext();
        Assert.AreEqual(1, await context.Columns.CountAsync());
    }

    [TestMethod]
    public async Task CreateTask_InvalidPriority_ReturnsBadRequestThroughHttpPipeline()
    {
        RequireDatabase();
        await _factory.ResetDatabaseAsync();

        var response = await _client.PostAsJsonAsync(
            "/api/tasks",
            new CreateTaskDto(1, "Invalid task", null, 6));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        StringAssert.Contains(await response.Content.ReadAsStringAsync(), "invalid");
    }

    [TestMethod]
    public async Task CreateBoard_ReturnsNoContentAndPersistsBoard()
    {
        RequireDatabase();
        await _factory.ResetDatabaseAsync();
        await using (var context = _factory.CreateContext())
        {
            context.Users.Add(new UserEntity { Id = 1 });
            await context.SaveChangesAsync();
        }

        var response = await _client.PostAsJsonAsync(
            "/api/boards",
            new CreateBoardDto("Created through API", "Description", 1, []));

        Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
        await using var verifyContext = _factory.CreateContext();
        Assert.IsTrue(await verifyContext.Boards.AnyAsync(board => board.Title == "Created through API"));
    }

    private static async Task<BoardEntity> SeedBoardAsync(BoardEntity board)
    {
        await using var context = _factory.CreateContext();
        var user = new UserEntity();
        context.Users.Add(user);
        await context.SaveChangesAsync();
        board.OwnerId = user.Id;
        context.Boards.Add(board);
        await context.SaveChangesAsync();
        return board;
    }

    private static void RequireDatabase()
    {
        if (!_factory.IsAvailable)
        {
            Assert.Inconclusive(_factory.SkipReason ?? "The PostgreSQL test container is unavailable.");
        }
    }
}
