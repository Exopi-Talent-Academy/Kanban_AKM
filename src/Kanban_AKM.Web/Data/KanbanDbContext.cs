using Kanban_AKM.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Kanban_AKM.Web.Data
{
    public class KanbanDbContext(DbContextOptions<KanbanDbContext> options) 
        : DbContext(options)
    {
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<BoardEntity> Boards { get; set; }
        public DbSet<ColumnEntity> Columns { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BoardEntity>()
                .HasOne(board => board.Owner)
                .WithMany(user => user.Boards)
                .HasForeignKey(board => board.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<BoardEntity>()
                .HasMany(board => board.Columns)
                .WithOne()
                .HasForeignKey("BoardEntityId")
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ColumnEntity>()
                .HasMany(column => column.Tasks)
                .WithOne()
                .HasForeignKey("ColumnEntityId")
                .OnDelete(DeleteBehavior.Cascade);
        }
    } 
}
