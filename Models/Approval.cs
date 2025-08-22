namespace ProjectHub.Api.Models;
public enum ApprovalStatus { Pending, Approved, Rejected }
public class Approval {
  public int Id { get; set; }
  public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public string? Comment { get; set; }
  public int TaskItemId { get; set; }
  public TaskItem? TaskItem { get; set; }
  public int RequestedById { get; set; }
  public int? ReviewedById { get; set; }
  public User? ReviewedBy { get; set; }
  public User? RequestedBy { get; set; }
}
