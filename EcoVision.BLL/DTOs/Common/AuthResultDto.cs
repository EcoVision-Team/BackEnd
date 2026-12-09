namespace EcoVision.BLL.DTOs.Common;

public record AuthResultDto(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc,
    string Name,
    string Role);
