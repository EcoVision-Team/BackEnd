namespace EcoVision.API.DTOs.Admins;

public record AdminResetPasswordRequest(string Email, string Token, string NewPassword, string ConfirmNewPassword);
