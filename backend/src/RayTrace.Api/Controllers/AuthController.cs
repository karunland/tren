using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Api.Controllers;

public sealed record LoginRequest(string Username, string Password);

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    RayTraceDbContext rayTraceDb,
    IConfiguration config,
    ILogger<AuthController> logger) : ControllerBase
{
    private readonly PasswordHasher<User> _hasher = new();

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await rayTraceDb.Users.FirstOrDefaultAsync(
            x => x.Username == request.Username && x.IsActive, ct);

        if (user is null)
        {
            logger.LogWarning("Başarısız giriş denemesi: kullanıcı bulunamadı ({Username})", request.Username);
            return Unauthorized(new { message = "Kullanıcı adı veya şifre hatalı." });
        }

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Başarısız giriş denemesi: hatalı şifre ({Username})", request.Username);
            return Unauthorized(new { message = "Kullanıcı adı veya şifre hatalı." });
        }

        var accessToken = CreateAccessToken(user);
        logger.LogInformation("Kullanıcı giriş yaptı: {Username} ({Role})", user.Username, user.Role);

        return Ok(new
        {
            accessToken,
            username = user.Username,
            role = user.Role
        });
    }

    private string CreateAccessToken(User user)
    {
        var key = config["Jwt:Key"] ?? throw new InvalidOperationException("jwt key yok.");
        var issuer = config["Jwt:Issuer"] ?? "RayTrace.Api";
        var audience = config["Jwt:Audience"] ?? "RayTrace.Client";
        var minutes = config.GetValue<int>("Jwt:AccessTokenMinutes");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
