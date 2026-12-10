using EcoVision.BLL.DTOs.Common;
using EcoVision.BLL.Interfaces;
using EcoVision.DAL.Repositories.Admins;
using EcoVision.DAL.Repositories.Students;
using EcoVision.DAL.UnitOfWorks;
using EcoVision.Models.Entities;

namespace EcoVision.BLL.Tests.Fakes;

internal sealed class FakeStudentRepository : IStudentRepository
{
    public List<Student> Students { get; } = [];

    public Task<Student?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(Students.FirstOrDefault(s => s.Id == id));

    public Task<Student?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Task.FromResult(Students.FirstOrDefault(s => s.Email == email));

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => Task.FromResult(Students.Any(s => s.Email == email));

    public Task AddAsync(Student student, CancellationToken ct = default)
    {
        Students.Add(student);
        return Task.CompletedTask;
    }
}

internal sealed class FakeStudentRefreshTokenRepository : IStudentRefreshTokenRepository
{
    public List<StudentRefreshToken> Tokens { get; } = [];

    public Task<StudentRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        => Task.FromResult(Tokens.FirstOrDefault(t => t.TokenHash == tokenHash));

    public Task AddAsync(StudentRefreshToken token, CancellationToken ct = default)
    {
        Tokens.Add(token);
        return Task.CompletedTask;
    }

    public Task RevokeAllAsync(Guid studentId, DateTime nowUtc, CancellationToken ct = default)
    {
        foreach (var token in Tokens.Where(t => t.StudentId == studentId && t.RevokedAtUtc is null))
        {
            token.RevokedAtUtc = nowUtc;
        }

        return Task.CompletedTask;
    }
}

internal sealed class FakeAdminRepository : IAdminRepository
{
    public List<Admin> Admins { get; } = [];

    public Task<Admin?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(Admins.FirstOrDefault(a => a.Id == id));

    public Task<Admin?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Task.FromResult(Admins.FirstOrDefault(a => a.Email == email));

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => Task.FromResult(Admins.Any(a => a.Email == email));

    public Task AddAsync(Admin admin, CancellationToken ct = default)
    {
        Admins.Add(admin);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveChangesCallCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        SaveChangesCallCount++;
        return Task.FromResult(1);
    }
}

internal sealed class FakePasswordService : IPasswordService
{
    public string Hash(string password) => $"hashed::{password}";

    public bool Verify(string password, string? passwordHash)
        => passwordHash == $"hashed::{password}";
}

internal sealed class FakeEmailSender : IEmailSender
{
    public List<(string ToEmail, string ToName, string ResetLink)> SentEmails { get; } = [];

    public Task SendPasswordResetAsync(string toEmail, string toName, string resetLink, CancellationToken ct = default)
    {
        SentEmails.Add((toEmail, toName, resetLink));
        return Task.CompletedTask;
    }
}
