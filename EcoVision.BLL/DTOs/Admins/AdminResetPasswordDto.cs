namespace EcoVision.BLL.DTOs.Admins;

public record AdminResetPasswordDto(string Email, string Token, string NewPassword, string ConfirmNewPassword);
