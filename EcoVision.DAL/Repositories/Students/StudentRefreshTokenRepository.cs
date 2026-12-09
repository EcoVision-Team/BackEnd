using EcoVision.DAL.Context;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoVision.DAL.Repositories.Students;

public class StudentRefreshTokenRepository : IStudentRefreshTokenRepository
{
    private readonly EcoVisionDbContext _context;
    public StudentRefreshTokenRepository(EcoVisionDbContext context) => _context = context;

    // Include the student so the service doesn't need a second query
    public Task<StudentRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        => _context.StudentRefreshTokens
                   .Include(t => t.Student)
                   .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public async Task AddAsync(StudentRefreshToken token, CancellationToken ct = default)
        => await _context.StudentRefreshTokens.AddAsync(token, ct);

    public async Task RevokeAllAsync(Guid studentId, DateTime nowUtc, CancellationToken ct = default)
    {
        var active = await _context.StudentRefreshTokens
            .Where(t => t.StudentId == studentId && t.RevokedAtUtc == null)
            .ToListAsync(ct);

        // Not saved here. The UnitOfWork saves everything in one go.
        foreach (var t in active) t.RevokedAtUtc = nowUtc;
    }
}