using EcoVision.Models.Entities;

namespace EcoVision.DAL.Repositories.Admins;

public interface IAdminRefreshTokenRepository
{
    Task<AdminRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(AdminRefreshToken token, CancellationToken ct = default);
    Task RevokeAllAsync(Guid adminId, DateTime nowUtc, CancellationToken ct = default);
}