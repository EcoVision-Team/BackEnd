using EcoVision.DAL.Context;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoVision.DAL.Repositories.Admins;

public class AdminRefreshTokenRepository : IAdminRefreshTokenRepository
{
    private readonly EcoVisionDbContext _context;
    public AdminRefreshTokenRepository(EcoVisionDbContext context) => _context = context;

    // Include the Admin so the service doesn't need a second query
    public Task<AdminRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        => _context.AdminRefreshTokens
                   .Include(t => t.Admin)
                   .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public async Task AddAsync(AdminRefreshToken token, CancellationToken ct = default)
        => await _context.AdminRefreshTokens.AddAsync(token, ct);

    public async Task RevokeAllAsync(Guid adminId, DateTime nowUtc, CancellationToken ct = default)
    {
        var active = await _context.AdminRefreshTokens
            .Where(t => t.AdminId == adminId && t.RevokedAtUtc == null)
            .ToListAsync(ct);

        // Not saved here. The UnitOfWork saves everything in one go.
        foreach (var t in active) t.RevokedAtUtc = nowUtc;
    }
}