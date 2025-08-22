using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ProjectHub.Api.Models;

namespace ProjectHub.Api.Auth;
public class TokenService {
  private readonly JwtSettings _settings;
  private readonly SymmetricSecurityKey _key;
  public TokenService(IOptions<JwtSettings> options) {
    _settings = options.Value;
    _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
  }
  public string CreateToken(User user) {
    var claims = new List<Claim> {
      new Claim(JwtRegisteredClaimNames.Sub, user.Email),
      new Claim(ClaimTypes.Role, user.Role.ToString()),
      new Claim("name", user.FullName ?? ""),
      new Claim("uid", user.Id.ToString())
    };
    var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
      claims: claims,
      expires: DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
      signingCredentials: creds
    );
    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
