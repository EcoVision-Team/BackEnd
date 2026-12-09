namespace EcoVision.BLL.Interfaces;

public interface ITokenStampValidator
{
    Task<bool> IsValidAsync(string? role, string? userIdClaim, string? stampClaim, CancellationToken ct = default);
}
