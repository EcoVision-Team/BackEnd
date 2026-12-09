using EcoVision.BLL.DTOs.Common;
using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Services.Common;
using EcoVision.BLL.Settings;
using EcoVision.DAL.Repositories.Students;
using EcoVision.DAL.UnitOfWorks;
using EcoVision.Models.Constants;
using EcoVision.Models.Entities;
using FluentValidation;
using Microsoft.Extensions.Options;
using static EcoVision.BLL.Validators.Common.ValidatorExtensions;

namespace EcoVision.BLL.Services.Students;

// Handles sessions: login, refresh, logout. Registration and password reset live elsewhere.
public class StudentAuthService : IStudentAuthService
{
    private readonly IStudentRepository _students;
    private readonly IStudentRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IRefreshTokenService _refreshService;
    private readonly JwtSettings _jwtSettings;
    private readonly IValidator<StudentLoginDto> _loginValidator;
    private readonly IValidator<StudentRefreshTokenDto> _refreshValidator;

    public StudentAuthService(
        IStudentRepository students, IStudentRefreshTokenRepository refreshTokens,
        IUnitOfWork uow, IPasswordService passwords, IJwtTokenGenerator jwt,
        IRefreshTokenService refreshService, IOptions<JwtSettings> jwtSettings,
        IValidator<StudentLoginDto> loginValidator,
        IValidator<StudentRefreshTokenDto> refreshValidator)
    {
        _students = students; _refreshTokens = refreshTokens; _uow = uow;
        _passwords = passwords; _jwt = jwt; _refreshService = refreshService;
        _jwtSettings = jwtSettings.Value;
        _loginValidator = loginValidator; _refreshValidator = refreshValidator;
    }

    public async Task<AuthResultDto> LoginAsync(StudentLoginDto dto, CancellationToken ct = default)
    {
        dto = dto with { Email = NormalizeEmail(dto.Email) };
        await _loginValidator.ValidateAndThrowAsync(dto, ct);

        var student = await _students.GetByEmailAsync(dto.Email, ct);

        // Always verify, even when the student is null, to keep response times similar
        var passwordOk = _passwords.Verify(dto.Password, student?.PasswordHash);

        // One generic error for every failure reason, so we don't reveal which part was wrong
        if (student is null || !student.IsActive || !passwordOk)
            throw new InvalidCredentialsException();

        student.LastLoginAtUtc = DateTime.UtcNow;
        var result = await IssueTokensAsync(student, ct);
        await _uow.SaveChangesAsync(ct);
        return result;
    }

    public async Task<AuthResultDto> RefreshAsync(StudentRefreshTokenDto dto, CancellationToken ct = default)
    {
        dto = dto with { RefreshToken = (dto.RefreshToken ?? "").Trim() };
        await _refreshValidator.ValidateAndThrowAsync(dto, ct);

        var stored = await _refreshTokens.GetByHashAsync(_refreshService.Hash(dto.RefreshToken), ct);
        if (stored is null) throw new InvalidRefreshTokenException();

        var student = stored.Student;
        var now = DateTime.UtcNow;

        // A revoked token being used again probably means it was stolen.
        // Kill every session for this user, not just this token.
        if (stored.RevokedAtUtc is not null)
        {
            student.SecurityStamp = StampGenerator.New();
            await _refreshTokens.RevokeAllAsync(student.Id, now, ct);
            await _uow.SaveChangesAsync(ct);
            throw new InvalidRefreshTokenException();
        }

        if (stored.ExpiresAtUtc <= now || !student.IsActive)
            throw new InvalidRefreshTokenException();

        // Rotation: each refresh token works exactly once, then a new pair is issued
        stored.RevokedAtUtc = now;
        var result = await IssueTokensAsync(student, ct);
        await _uow.SaveChangesAsync(ct);
        return result;
    }

    public async Task LogoutAsync(StudentRefreshTokenDto dto, CancellationToken ct = default)
    {
        dto = dto with { RefreshToken = (dto.RefreshToken ?? "").Trim() };
        await _refreshValidator.ValidateAndThrowAsync(dto, ct);

        var stored = await _refreshTokens.GetByHashAsync(_refreshService.Hash(dto.RefreshToken), ct);

        // Idempotent: logging out twice (or with an unknown token) is not an error
        if (stored is null || stored.RevokedAtUtc is not null) return;

        stored.RevokedAtUtc = DateTime.UtcNow;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task LogoutAllAsync(Guid studentId, CancellationToken ct = default)
    {
        var student = await _students.GetByIdAsync(studentId, ct);
        if (student is null) return;

        // New stamp invalidates all existing access tokens immediately,
        // and revoking the refresh tokens stops new ones from being minted.
        student.SecurityStamp = StampGenerator.New();
        await _refreshTokens.RevokeAllAsync(student.Id, DateTime.UtcNow, ct);
        await _uow.SaveChangesAsync(ct);
    }

    // Builds an access token + refresh token pair. The caller is responsible for saving.
    private async Task<AuthResultDto> IssueTokensAsync(Student student, CancellationToken ct)
    {
        var access = _jwt.Generate(student.Id, student.Name, student.Email,
                                   RoleNames.Student, student.SecurityStamp);

        var (token, hash) = _refreshService.Create();
        var expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

        // Only the hash is stored. The raw token goes back to the client once and is never saved.
        await _refreshTokens.AddAsync(new StudentRefreshToken
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            TokenHash = hash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = expires
        }, ct);

        return new AuthResultDto(access.Token, access.ExpiresAtUtc, token, expires,
                                 student.Name, RoleNames.Student);
    }
}