namespace ProjectHub.Api.Models;
public enum TaskStatus { Todo, InProgress, Done }
public class TaskItem {
  public int Id { get; set; }
  public string Title { get; set; } = default!;
  public string? Description { get; set; }
  public TaskStatus Status { get; set; } = TaskStatus.Todo;
  public int ProjectId { get; set; }
  public Project? Project { get; set; }
  public int? AssigneeId { get; set; }
  public User? Assignee { get; set; }
  public Approval? Approval { get; set; }
}
