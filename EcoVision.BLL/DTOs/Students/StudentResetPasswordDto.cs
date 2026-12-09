namespace EcoVision.BLL.DTOs.Students;

public record StudentResetPasswordDto(string Email, string Token, string NewPassword, string ConfirmNewPassword);
