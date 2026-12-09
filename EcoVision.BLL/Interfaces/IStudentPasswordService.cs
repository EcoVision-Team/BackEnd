using EcoVision.BLL.DTOs.Students;

namespace EcoVision.BLL.Interfaces;

public interface IStudentPasswordService
{
    Task ForgotPasswordAsync(StudentForgotPasswordDto dto, CancellationToken ct = default);
    Task ResetPasswordAsync(StudentResetPasswordDto dto, CancellationToken ct = default);
}
