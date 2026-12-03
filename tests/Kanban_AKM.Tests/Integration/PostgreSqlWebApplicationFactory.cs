using Kanban_AKM.Web.Data;
using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace Kanban_AKM.Tests.Integration;

public sealed class PostgreSqlWebApplicationFactory : WebApplicationFactory<Program>
{
    private PostgreSqlContainer? _container;
    public string? SkipReason { get; private set; }
    public bool IsAvailable => _container is not null;

    public async Task InitializeAsync()
    {
        try
        {
            _container = new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .WithDatabase("kanban_api_tests")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();

            await _container.StartAsync();

            await using var context = CreateContext();
            await context.Database.MigrateAsync();
        }
        catch (DockerUnavailableException exception)
        {
            SkipReason = $"Docker is unavailable: {exception.Message}";
        }
    }

    public async Task ResetDatabaseAsync()
    {
        await using var context = CreateContext();
        await context.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE \"Tasks\", \"Columns\", \"Boards\", \"Users\" RESTART IDENTITY CASCADE");
    }

    public KanbanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<KanbanDbContext>()
            .UseNpgsql(_container!.GetConnectionString())
            .Options;

        return new KanbanDbContext(options);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<KanbanDbContext>>();
            services.AddDbContext<KanbanDbContext>(options =>
                options.UseNpgsql(_container!.GetConnectionString()));
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _container?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }

        base.Dispose(disposing);
    }
}
