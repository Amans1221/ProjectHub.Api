using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.Api.Auth;
using ProjectHub.Api.Data;
using ProjectHub.Api.DTOs;
using ProjectHub.Api.Models;

namespace ProjectHub.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
  private readonly ApplicationDbContext _db;
  private readonly TokenService _tokens;
  public AuthController(ApplicationDbContext db, TokenService tokens) { _db = db; _tokens = tokens; }

  [HttpPost("register")]
  public async Task<ActionResult<AuthResponse>> Register(RegisterDto dto) {
    if (await _db.Users.AnyAsync(x => x.Email == dto.Email)) return BadRequest("Email taken");
    if (!Enum.TryParse<Role>(dto.Role, out var role)) role = Role.User;
    var user = new User { Email = dto.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), FullName = dto.FullName, Role = role };
    _db.Users.Add(user); await _db.SaveChangesAsync();
    var token = _tokens.CreateToken(user);
    return new AuthResponse(token, user.Email, user.Role.ToString(), user.FullName);
  }

  [HttpPost("login")]
  public async Task<ActionResult<AuthResponse>> Login(LoginDto dto) {
    var user = await _db.Users.SingleOrDefaultAsync(x => x.Email == dto.Email);
    if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return Unauthorized("Invalid credentials");
    var token = _tokens.CreateToken(user);
    return new AuthResponse(token, user.Email, user.Role.ToString(), user.FullName);
  }
}
