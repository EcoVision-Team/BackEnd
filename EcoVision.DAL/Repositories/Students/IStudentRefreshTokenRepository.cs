using EcoVision.Models.Entities;

namespace EcoVision.DAL.Repositories.Students;

public interface IStudentRefreshTokenRepository
{
    Task<StudentRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(StudentRefreshToken token, CancellationToken ct = default);
    Task RevokeAllAsync(Guid studentId, DateTime nowUtc, CancellationToken ct = default);
}