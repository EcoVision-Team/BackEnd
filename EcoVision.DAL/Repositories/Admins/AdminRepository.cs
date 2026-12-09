using EcoVision.DAL.Context;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoVision.DAL.Repositories.Admins;

public class AdminRepository : IAdminRepository
{
    private readonly EcoVisionDbContext _context;
    public AdminRepository(EcoVisionDbContext context) => _context = context;

    // These return tracked entities, so changes made by the caller
    // are saved when the UnitOfWork calls SaveChangesAsync.
    public Task<Admin?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Admins.FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<Admin?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _context.Admins.FirstOrDefaultAsync(a => a.Email == email, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => _context.Admins.AnyAsync(a => a.Email == email, ct);

    public async Task AddAsync(Admin admin, CancellationToken ct = default)
        => await _context.Admins.AddAsync(admin, ct);
}