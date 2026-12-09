using EcoVision.BLL.DTOs.Admins;

namespace EcoVision.BLL.Interfaces;

public interface IAdminSeedService
{
    Task EnsureAdminExistsAsync(AdminCreateDto dto, CancellationToken ct = default);
}
