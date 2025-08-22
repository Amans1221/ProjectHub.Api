using Microsoft.EntityFrameworkCore;
using ProjectHub.Api.Models;
using TaskStatusModel = ProjectHub.Api.Models.TaskStatus;

namespace ProjectHub.Api.Data;
public class ApplicationDbContext : DbContext {
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
  public DbSet<User> Users => Set<User>();
  public DbSet<Project> Projects => Set<Project>();
  public DbSet<TaskItem> Tasks => Set<TaskItem>();
  public DbSet<Tag> Tags => Set<Tag>();
  public DbSet<Milestone> Milestones => Set<Milestone>();
  public DbSet<Approval> Approvals => Set<Approval>();

  protected override void OnModelCreating(ModelBuilder b) {
    b.Entity<User>().HasIndex(u => u.Email).IsUnique();
    b.Entity<Project>().HasOne(p => p.Owner).WithMany(u => u.Projects).HasForeignKey(p => p.OwnerId);
    b.Entity<TaskItem>().HasOne(t => t.Project).WithMany(p => p.Tasks).HasForeignKey(t => t.ProjectId);
    b.Entity<TaskItem>().HasOne(t => t.Assignee).WithMany().HasForeignKey(t => t.AssigneeId);
    b.Entity<Tag>().HasOne(t => t.Project).WithMany(p => p.Tags).HasForeignKey(t => t.ProjectId);
    b.Entity<Milestone>().HasOne(m => m.Project).WithMany(p => p.Milestones).HasForeignKey(m => m.ProjectId);
    b.Entity<Approval>().HasOne(a => a.TaskItem).WithOne(t => t.Approval).HasForeignKey<Approval>(a => a.TaskItemId);
  }
}

public static class SeedData {
  public static async Task SeedAsync(ApplicationDbContext db, ProjectHub.Api.Auth.TokenService tokens) {
    if (!db.Users.Any()) {
      db.Users.AddRange(
        new User { Email="admin@example.com", PasswordHash=BCrypt.Net.BCrypt.HashPassword("Pass@123"), Role=Role.Admin, FullName="Admin User" },
        new User { Email="manager@example.com", PasswordHash=BCrypt.Net.BCrypt.HashPassword("Pass@123"), Role=Role.Manager, FullName="Manager User" },
        new User { Email="user@example.com", PasswordHash=BCrypt.Net.BCrypt.HashPassword("Pass@123"), Role=Role.User, FullName="Regular User" }
      );
      await db.SaveChangesAsync();
    }
    if (!db.Projects.Any()) {
      var owner = db.Users.First(u => u.Email=="manager@example.com");
      var p = new Project { Name="Website Revamp", Description="Modernize marketing site", OwnerId=owner.Id, StartDate=DateTime.UtcNow };
      p.Tags.Add(new Tag { Name="UI/UX" });
      p.Tags.Add(new Tag { Name="SEO" });
      p.Milestones.Add(new Milestone { Title="MVP", DueDate=DateTime.UtcNow.AddDays(14) });
      db.Projects.Add(p);
      await db.SaveChangesAsync();
            db.Tasks.AddRange(
            new TaskItem { Title = "Landing Page", ProjectId = p.Id, Status = TaskStatusModel.InProgress, AssigneeId = owner.Id },
            new TaskItem { Title = "Blog Module", ProjectId = p.Id, Status = TaskStatusModel.Todo }
        );

            await db.SaveChangesAsync();
    }
  }
}
