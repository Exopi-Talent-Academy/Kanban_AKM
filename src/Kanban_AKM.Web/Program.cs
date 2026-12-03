using Kanban_AKM.Web.Data;
using Kanban_AKM.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<KanbanDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IBoardService, BoardService>();
builder.Services.AddScoped<IColumnService, ColumnService>();
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await MigrateDatabaseAsync(app);
}

// Configure the HTTP request pipeline.

if (args.Contains("--seed-test-data", StringComparer.OrdinalIgnoreCase))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "Test data can only be seeded when ASPNETCORE_ENVIRONMENT is Development.");
    }

    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();

    await DevelopmentTestDataSeeder.SeedAsync(db);

    return;
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

static async Task MigrateDatabaseAsync(WebApplication app)
{
    const int maxAttempts = 10;
    const int retryDelaySeconds = 2;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            await using var scope = app.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();

            await db.Database.MigrateAsync();
            app.Logger.LogInformation("Database migrations applied successfully.");
            return;
        }
        catch (Exception exception) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning(
                exception,
                "Database migration attempt {Attempt} of {MaxAttempts} failed. Retrying in {RetryDelaySeconds} seconds.",
                attempt,
                maxAttempts,
                retryDelaySeconds);

            await Task.Delay(TimeSpan.FromSeconds(retryDelaySeconds));
        }
    }

    throw new InvalidOperationException(
        "Database migrations could not be applied after multiple attempts.");
}

app.Run();

