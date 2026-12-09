using System.Security.Cryptography;
using System.Text;
using EcoVision.BLL.Interfaces;

namespace EcoVision.BLL.Services.Common;

public class ResetTokenService : IResetTokenService
{
    public (string Token, string Hash) Create()
    {
        // 32 bytes from a cryptographic RNG (not System.Random), written as 64 hex chars
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        return (token, Hash(token));
    }

    // SHA-256 is enough here because the token is already long and random
    public string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();

    public bool Matches(string token, string? storedHash)
    {
        if (storedHash is null) return false;

        // Fixed-time comparison so timing differences don't reveal how much of the hash matched
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Hash(token.ToLowerInvariant())),
            Encoding.UTF8.GetBytes(storedHash));
    }
}