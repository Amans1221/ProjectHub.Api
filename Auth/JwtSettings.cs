namespace ProjectHub.Api.Auth;
public class JwtSettings {
  public string Key { get; set; } = "dev-secret-key-change-me";
  public int ExpiryMinutes { get; set; } = 60;
}
