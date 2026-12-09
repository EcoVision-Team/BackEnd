namespace EcoVision.API.DTOs.Students;

public record StudentResetPasswordRequest(string Email, string Token, string NewPassword, string ConfirmNewPassword);
