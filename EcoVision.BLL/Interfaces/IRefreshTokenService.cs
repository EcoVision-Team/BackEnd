namespace EcoVision.BLL.Interfaces;

public interface IRefreshTokenService
{
    (string Token, string Hash) Create();
    string Hash(string token);
}