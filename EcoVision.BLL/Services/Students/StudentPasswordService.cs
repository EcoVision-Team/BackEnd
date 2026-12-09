using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Services.Common;
using EcoVision.BLL.Settings;
using EcoVision.DAL.Repositories.Students;
using EcoVision.DAL.UnitOfWorks;
using FluentValidation;
using Microsoft.Extensions.Options;
using static EcoVision.BLL.Validators.Common.ValidatorExtensions;

namespace EcoVision.BLL.Services.Students;

public class StudentPasswordService : IStudentPasswordService
{
    private readonly IStudentRepository _students;
    private readonly IStudentRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IResetTokenService _tokens;
    private readonly IEmailSender _email;
    private readonly PasswordResetSettings _resetSettings;
    private readonly IValidator<StudentForgotPasswordDto> _forgotValidator;
    private readonly IValidator<StudentResetPasswordDto> _resetValidator;

    public StudentPasswordService(
        IStudentRepository students, IStudentRefreshTokenRepository refreshTokens,
        IUnitOfWork uow, IPasswordService passwords, IResetTokenService tokens,
        IEmailSender email, IOptions<PasswordResetSettings> resetSettings,
        IValidator<StudentForgotPasswordDto> forgotValidator,
        IValidator<StudentResetPasswordDto> resetValidator)
    {
        _students = students; _refreshTokens = refreshTokens; _uow = uow;
        _passwords = passwords; _tokens = tokens; _email = email;
        _resetSettings = resetSettings.Value;
        _forgotValidator = forgotValidator; _resetValidator = resetValidator;
    }

    public async Task ForgotPasswordAsync(StudentForgotPasswordDto dto, CancellationToken ct = default)
    {
        dto = dto with { Email = NormalizeEmail(dto.Email) };
        await _forgotValidator.ValidateAndThrowAsync(dto, ct);

        var student = await _students.GetByEmailAsync(dto.Email, ct);

        // Return silently if there's no such student. The controller answers the same way
        // either way, so nobody can use this endpoint to find out who is registered.
        if (student is null || !student.IsActive) return;

        var (token, hash) = _tokens.Create();
        student.PasswordResetTokenHash = hash;   // store the hash only
        student.PasswordResetTokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(_resetSettings.TokenExpiryMinutes);
        await _uow.SaveChangesAsync(ct);

        // The raw token only travels inside the emailed link
        var link = $"{_resetSettings.StudentFrontendUrl}?email={Uri.EscapeDataString(student.Email)}&token={token}";
        await _email.SendPasswordResetAsync(student.Email, student.Name, link, ct);
    }

    public async Task ResetPasswordAsync(StudentResetPasswordDto dto, CancellationToken ct = default)
    {
        dto = dto with { Email = NormalizeEmail(dto.Email), Token = (dto.Token ?? "").Trim() };
        await _resetValidator.ValidateAndThrowAsync(dto, ct);

        var student = await _students.GetByEmailAsync(dto.Email, ct);

        var valid = student is { IsActive: true }
                    && student.PasswordResetTokenExpiresAtUtc > DateTime.UtcNow
                    && _tokens.Matches(dto.Token, student.PasswordResetTokenHash);

        // Same error whether the email is unknown, the token is wrong, or it has expired
        if (!valid) throw new InvalidResetTokenException();

        student!.PasswordHash = _passwords.Hash(dto.NewPassword);

        // Reset tokens are single-use
        student.PasswordResetTokenHash = null;
        student.PasswordResetTokenExpiresAtUtc = null;

        // After a password change, every existing session should stop working
        student.SecurityStamp = StampGenerator.New();
        await _refreshTokens.RevokeAllAsync(student.Id, DateTime.UtcNow, ct);

        await _uow.SaveChangesAsync(ct);
    }
}