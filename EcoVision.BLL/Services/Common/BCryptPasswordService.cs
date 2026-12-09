using EcoVision.BLL.Interfaces;

namespace EcoVision.BLL.Services.Common;

public class BCryptPasswordService : IPasswordService
{
    // Higher means slower hashing, which makes brute-force attacks more expensive.
    private const int WorkFactor = 12;

    // Computed once at startup. Used to burn the same CPU time when the email doesn't exist.
    private static readonly string DummyHash =
        BCrypt.Net.BCrypt.EnhancedHashPassword("dummy-password-for-timing", WorkFactor);

    // "Enhanced" pre-hashes the password, which avoids BCrypt's 72-byte input limit.
    public string Hash(string password)
        => BCrypt.Net.BCrypt.EnhancedHashPassword(password, WorkFactor);

    public bool Verify(string password, string? hash)
    {
        if (hash is null)
        {
            // User not found: do a fake verification so the response time looks the same
            // as for a real user. Otherwise attackers could probe which emails exist.
            BCrypt.Net.BCrypt.EnhancedVerify(password, DummyHash);
            return false;
        }

        return BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
    }
}