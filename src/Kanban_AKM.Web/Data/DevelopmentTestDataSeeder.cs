using Kanban_AKM.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban_AKM.Web.Data;

public class DevelopmentTestDataSeeder
    {
        private const string TestBoardTitle = "Temporary Test Board";

        public static async Task SeedAsync(
            KanbanDbContext db,
            CancellationToken cancellationToken = default)
        {
            if (await db.Boards.AnyAsync(
                    board => board.Title == TestBoardTitle,
                    cancellationToken))
            {
                Console.WriteLine($"Seed data already exists: {TestBoardTitle}");
                return;
            }

            var user = new UserEntity();
            db.Users.Add(user);
            await db.SaveChangesAsync(cancellationToken);

            var board = new BoardEntity
            {
                Title = TestBoardTitle,
                Description = "Development data for testing the Kanban frontend.",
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
                            Title = "Connect the frontend",
                            Description = "Load board data from the API.",
                            Priority = 0,
                            CreationDate = DateTime.UtcNow
                        },
                        new TaskEntity
                        {
                            Title = "Polish the board",
                            Description = "Review spacing and colors.",
                            Priority = 1,
                            CreationDate = DateTime.UtcNow
                        }
                    ]
                },
                new ColumnEntity
                {
                    Title = "In progress",
                    Position = 2,
                    Tasks =
                    [
                        new TaskEntity
                        {
                            Title = "Test editing a note",
                            Description = "Update the title and description.",
                            Priority = 0,
                            CreationDate = DateTime.UtcNow,
                            DeadLine = DateTime.UtcNow.AddDays(3)
                        }
                    ]
                },
                new ColumnEntity
                {
                    Title = "Done",
                    Position = 3,
                    Tasks =
                    [
                        new TaskEntity
                        {
                            Title = "Create the frontend",
                            Description = "Set up the initial React board.",
                            Priority = 0,
                            CreationDate = DateTime.UtcNow
                        }
                    ]
                }
                ]
            };

            db.Boards.Add(board);
            await db.SaveChangesAsync(cancellationToken);

            Console.WriteLine(
                $"Seeded board '{board.Title}' (ID: {board.Id}) for user {user.Id}.");
        }
}
