using EcoVision.DAL.Context;
using EcoVision.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoVision.DAL.Repositories.Students;

public class StudentRepository : IStudentRepository
{
    private readonly EcoVisionDbContext _context;
    public StudentRepository(EcoVisionDbContext context) => _context = context;

    // These return tracked entities, so changes made by the caller
    // are saved when the UnitOfWork calls SaveChangesAsync.
    public Task<Student?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Students.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Student?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _context.Students.FirstOrDefaultAsync(s => s.Email == email, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => _context.Students.AnyAsync(s => s.Email == email, ct);

    public async Task AddAsync(Student student, CancellationToken ct = default)
        => await _context.Students.AddAsync(student, ct);
}