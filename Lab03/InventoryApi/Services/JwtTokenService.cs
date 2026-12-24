using System.Text;
using InventoryApi.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace InventoryApi.Services;

public sealed class JwtTokenService(IConfiguration configuration)
{
    public AuthResponse CreateToken(AppUser user)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Missing Jwt:Key configuration.");
        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Missing Jwt:Issuer configuration.");
        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Missing Jwt:Audience configuration.");
        var expiresMinutes = configuration.GetValue<int?>("Jwt:ExpiresMinutes") ?? 120;

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // ใช้ชื่อ claim แบบมาตรฐาน JWT (sub, unique_name, role) ตรงกับ MapInboundClaims = false
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            Expires = expiresAtUtc,
            SigningCredentials = credentials,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [JwtRegisteredClaimNames.UniqueName] = user.Username,
                ["role"] = user.Role,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            }
        };

        var token = new JsonWebTokenHandler().CreateToken(tokenDescriptor);
        return new AuthResponse(token, user.Username, user.Role, expiresAtUtc);
    }
}