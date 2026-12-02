using Kanban_AKM.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Tests.Helpers;

public static class DatabaseHelper
{
    public static async Task ClearAsync(
        KanbanDbContext context,
        CancellationToken cancellationToken = default)
    {
        context.Tasks.RemoveRange(await context.Tasks.ToListAsync(cancellationToken));
        context.Columns.RemoveRange(await context.Columns.ToListAsync(cancellationToken));
        context.Boards.RemoveRange(await context.Boards.ToListAsync(cancellationToken));
        context.Users.RemoveRange(await context.Users.ToListAsync(cancellationToken));

        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task<TEntity> AddAsync<TEntity>(
        KanbanDbContext context,
        TEntity entity,
        CancellationToken cancellationToken = default)
        where TEntity : class
    {
        await context.Set<TEntity>().AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public static async Task AddRangeAsync<TEntity>(
        KanbanDbContext context,
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default)
        where TEntity : class
    {
        await context.Set<TEntity>().AddRangeAsync(entities, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public static Task SaveChangesAsync(
        KanbanDbContext context,
        CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
