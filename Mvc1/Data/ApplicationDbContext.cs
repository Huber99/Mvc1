using Microsoft.EntityFrameworkCore;
using Mvc1.Models;

namespace Mvc1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet — имена должны совпадать с названиями моделей
        public DbSet<User> Users { get; set; }
        public DbSet<UserTask> UserTasks { get; set; }      // ← UserTasks, не Tasks!
        public DbSet<TaskLog> TaskLogs { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TaskTag> TaskTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Составной первичный ключ для TaskTag
            modelBuilder.Entity<TaskTag>()
                .HasKey(tt => new { tt.UserTaskId, tt.TagId });

            // Уникальность Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Уникальность имени тега в рамках пользователя
            modelBuilder.Entity<Tag>()
                .HasIndex(t => new { t.UserId, t.Name })
                .IsUnique();

            // Связи и каскадное удаление
            modelBuilder.Entity<UserTask>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(ut => ut.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskLog>()
                .HasOne(tl => tl.UserTask)
                .WithMany(ut => ut.Logs)
                .HasForeignKey(tl => tl.UserTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskTag>()
                .HasOne(tt => tt.UserTask)
                .WithMany(ut => ut.TaskTags)
                .HasForeignKey(tt => tt.UserTaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskTag>()
                .HasOne(tt => tt.Tag)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}