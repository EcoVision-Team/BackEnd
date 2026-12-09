using EcoVision.Models.Entities;

namespace EcoVision.DAL.Repositories.Admins;

public interface IAdminRepository
{
    Task<Admin?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Admin?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(Admin admin, CancellationToken ct = default);
}