using System.Security.Cryptography;
using System.Text;
using EcoVision.BLL.Interfaces;

namespace EcoVision.BLL.Services.Common;

public class RefreshTokenService : IRefreshTokenService
{
    public (string Token, string Hash) Create()
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        return (token, Hash(token));
    }

    // Lowercase first so the same token always produces the same hash
    public string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token.ToLowerInvariant())))
                  .ToLowerInvariant();
}