using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EcoVision.BLL.DTOs.Common;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EcoVision.BLL.Services.Common;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtSettings _s;
    public JwtTokenGenerator(IOptions<JwtSettings> options) => _s = options.Value;

    public AccessTokenDto Generate(Guid userId, string name, string email, string role, string securityStamp)
    {
        var expires = DateTime.UtcNow.AddMinutes(_s.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),  // unique id per token
            new(ClaimTypes.Role, role),                                   // used by [Authorize(Roles = ...)]
            new("stamp", securityStamp)                                   // checked on every request, see TokenStampValidator
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_s.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(_s.Issuer, _s.Audience, claims,
                                         expires: expires, signingCredentials: creds);

        return new AccessTokenDto(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}