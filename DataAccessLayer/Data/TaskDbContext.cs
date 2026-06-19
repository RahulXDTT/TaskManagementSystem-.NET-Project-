using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.DataAccessLayer.Models;

namespace TaskManagementSystem.DataAccessLayer.Data;

public class TaskDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public DbSet<TaskInfo> Tasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=TMSDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(u => u.AssignedTasks)
            .WithOne(t => t.AssignedUser)
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<TaskInfo>().ToTable("Tasks");
    }
}
