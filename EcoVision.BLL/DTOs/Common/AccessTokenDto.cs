namespace EcoVision.BLL.DTOs.Common;

public record AccessTokenDto(string Token, DateTime ExpiresAtUtc);