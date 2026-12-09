using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.DTOs.Common;

namespace EcoVision.BLL.Interfaces;

public interface IAdminAuthService
{
    Task<AuthResultDto> LoginAsync(AdminLoginDto dto, CancellationToken ct = default);
    Task<AuthResultDto> RefreshAsync(AdminRefreshTokenDto dto, CancellationToken ct = default);
    Task LogoutAsync(AdminRefreshTokenDto dto, CancellationToken ct = default);
    Task LogoutAllAsync(Guid adminId, CancellationToken ct = default);
}
