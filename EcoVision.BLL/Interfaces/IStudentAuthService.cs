using EcoVision.BLL.DTOs.Common;
using EcoVision.BLL.DTOs.Students;

namespace EcoVision.BLL.Interfaces;

public interface IStudentAuthService
{
    Task<AuthResultDto> LoginAsync(StudentLoginDto dto, CancellationToken ct = default);
    Task<AuthResultDto> RefreshAsync(StudentRefreshTokenDto dto, CancellationToken ct = default);
    Task LogoutAsync(StudentRefreshTokenDto dto, CancellationToken ct = default);
    Task LogoutAllAsync(Guid studentId, CancellationToken ct = default);
}
