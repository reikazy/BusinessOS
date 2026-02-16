using BusinessOS.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessOS.Data
{
    

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Document> Documents => Set<Document>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // Уникальный email
            mb.Entity<User>()
              .HasIndex(u => u.Email)
              .IsUnique();

            // Project → User (владелец). RESTRICT: нельзя удалить пользователя с проектами
            mb.Entity<Project>()
              .HasOne(p => p.Owner)
              .WithMany(u => u.OwnedProjects)
              .HasForeignKey(p => p.OwnerId)
              .OnDelete(DeleteBehavior.Restrict);

            // TaskItem → Project. SET NULL: проект удалён — задача остаётся без проекта
            mb.Entity<TaskItem>()
              .HasOne(t => t.Project)
              .WithMany(p => p.Tasks)
              .HasForeignKey(t => t.ProjectId)
              .OnDelete(DeleteBehavior.SetNull);

            // TaskItem → User (исполнитель). SET NULL: снять назначение при деактивации
            mb.Entity<TaskItem>()
              .HasOne(t => t.Assignee)
              .WithMany(u => u.AssignedTasks)
              .HasForeignKey(t => t.AssigneeId)
              .OnDelete(DeleteBehavior.SetNull);

            // Comment → TaskItem. CASCADE: комментарии удаляются вместе с задачей
            mb.Entity<Comment>()
              .HasOne(c => c.Task)
              .WithMany(t => t.Comments)
              .HasForeignKey(c => c.TaskId)
              .OnDelete(DeleteBehavior.Cascade);

            // Document → User. SET NULL: документ остаётся после деактивации автора
            mb.Entity<Document>()
              .HasOne(d => d.UploadedBy)
              .WithMany(u => u.Documents)
              .HasForeignKey(d => d.UploadedById)
              .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
