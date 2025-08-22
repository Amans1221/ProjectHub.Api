namespace ProjectHub.Api.Models;
public class Tag {
  public int Id { get; set; }
  public string Name { get; set; } = default!;
  public int ProjectId { get; set; }
  public Project? Project { get; set; }
}
