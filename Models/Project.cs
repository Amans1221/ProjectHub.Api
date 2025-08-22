namespace ProjectHub.Api.Models;
public class Project {
  public int Id { get; set; }
  public string Name { get; set; } = default!;
  public string? Description { get; set; }
  public DateTime StartDate { get; set; } = DateTime.UtcNow;
  public DateTime? EndDate { get; set; }
  public List<TaskItem> Tasks { get; set; } = new();
  public List<Tag> Tags { get; set; } = new();
  public List<Milestone> Milestones { get; set; } = new();
  public int OwnerId { get; set; }
  public User? Owner { get; set; }
}
