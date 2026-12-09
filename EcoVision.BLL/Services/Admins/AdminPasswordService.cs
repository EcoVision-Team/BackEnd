using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Services.Common;
using EcoVision.BLL.Settings;
using EcoVision.DAL.Repositories.Admins;
using EcoVision.DAL.UnitOfWorks;
using FluentValidation;
using Microsoft.Extensions.Options;
using static EcoVision.BLL.Validators.Common.ValidatorExtensions;

namespace EcoVision.BLL.Services.Admins;

public class AdminPasswordService : IAdminPasswordService
{
    private readonly IAdminRepository _admins;
    private readonly IAdminRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IResetTokenService _tokens;
    private readonly IEmailSender _email;
    private readonly PasswordResetSettings _resetSettings;
    private readonly IValidator<AdminForgotPasswordDto> _forgotValidator;
    private readonly IValidator<AdminResetPasswordDto> _resetValidator;

    public AdminPasswordService(
        IAdminRepository admins, IAdminRefreshTokenRepository refreshTokens,
        IUnitOfWork uow, IPasswordService passwords, IResetTokenService tokens,
        IEmailSender email, IOptions<PasswordResetSettings> resetSettings,
        IValidator<AdminForgotPasswordDto> forgotValidator,
        IValidator<AdminResetPasswordDto> resetValidator)
    {
        _admins = admins; _refreshTokens = refreshTokens; _uow = uow;
        _passwords = passwords; _tokens = tokens; _email = email;
        _resetSettings = resetSettings.Value;
        _forgotValidator = forgotValidator; _resetValidator = resetValidator;
    }

    public async Task ForgotPasswordAsync(AdminForgotPasswordDto dto, CancellationToken ct = default)
    {
        dto = dto with { Email = NormalizeEmail(dto.Email) };
        await _forgotValidator.ValidateAndThrowAsync(dto, ct);

        var admin = await _admins.GetByEmailAsync(dto.Email, ct);

        // Silent return so the endpoint never reveals whether an email exists
        if (admin is null || !admin.IsActive) return;

        var (token, hash) = _tokens.Create();
        admin.PasswordResetTokenHash = hash;
        admin.PasswordResetTokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(_resetSettings.TokenExpiryMinutes);
        await _uow.SaveChangesAsync(ct);

        var link = $"{_resetSettings.AdminFrontendUrl}?email={Uri.EscapeDataString(admin.Email)}&token={token}";
        await _email.SendPasswordResetAsync(admin.Email, admin.Name, link, ct);
    }

    public async Task ResetPasswordAsync(AdminResetPasswordDto dto, CancellationToken ct = default)
    {
        dto = dto with { Email = NormalizeEmail(dto.Email), Token = (dto.Token ?? "").Trim() };
        await _resetValidator.ValidateAndThrowAsync(dto, ct);

        var admin = await _admins.GetByEmailAsync(dto.Email, ct);

        var valid = admin is { IsActive: true }
                    && admin.PasswordResetTokenExpiresAtUtc > DateTime.UtcNow
                    && _tokens.Matches(dto.Token, admin.PasswordResetTokenHash);

        if (!valid) throw new InvalidResetTokenException();

        admin!.PasswordHash = _passwords.Hash(dto.NewPassword);
        admin.PasswordResetTokenHash = null;
        admin.PasswordResetTokenExpiresAtUtc = null;

        // Log the admin out everywhere after a password change
        admin.SecurityStamp = StampGenerator.New();
        await _refreshTokens.RevokeAllAsync(admin.Id, DateTime.UtcNow, ct);

        await _uow.SaveChangesAsync(ct);
    }
}