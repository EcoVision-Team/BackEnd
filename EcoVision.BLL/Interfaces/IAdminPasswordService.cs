using EcoVision.BLL.DTOs.Admins;

namespace EcoVision.BLL.Interfaces;

public interface IAdminPasswordService
{
    Task ForgotPasswordAsync(AdminForgotPasswordDto dto, CancellationToken ct = default);
    Task ResetPasswordAsync(AdminResetPasswordDto dto, CancellationToken ct = default);
}
