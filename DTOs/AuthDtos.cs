namespace ProjectHub.Api.DTOs;
public record RegisterDto(string Email, string Password, string FullName, string Role);
public record LoginDto(string Email, string Password);
public record AuthResponse(string Token, string Email, string Role, string FullName);
