namespace EcoVision.BLL.Interfaces;

public interface IResetTokenService
{
    (string Token, string Hash) Create();
    string Hash(string token);
    bool Matches(string token, string? storedHash);
}