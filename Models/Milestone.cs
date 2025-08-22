namespace ProjectHub.Api.Models;
public class Milestone {
  public int Id { get; set; }
  public string Title { get; set; } = default!;
  public DateTime DueDate { get; set; }
  public bool Completed { get; set; }
  public int ProjectId { get; set; }
  public Project? Project { get; set; }
}
