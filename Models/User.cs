namespace ProjectHub.Api.Models;
public enum Role { Admin, Manager, User }
public class User {
  public int Id { get; set; }
  public string Email { get; set; } = default!;
  public string PasswordHash { get; set; } = default!;
  public Role Role { get; set; } = Role.User;
  public string FullName { get; set; } = "";
  public List<Project> Projects { get; set; } = new();
}
