using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.DTOs.Common;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Services.Common;
using EcoVision.BLL.Settings;
using EcoVision.DAL.Repositories.Admins;
using EcoVision.DAL.UnitOfWorks;
using EcoVision.Models.Constants;
using EcoVision.Models.Entities;
using FluentValidation;
using Microsoft.Extensions.Options;
using static EcoVision.BLL.Validators.Common.ValidatorExtensions;

namespace EcoVision.BLL.Services.Admins;

// Mirrors StudentAuthService on purpose. The two roles don't share any business logic.
public class AdminAuthService : IAdminAuthService
{
    private readonly IAdminRepository _admins;
    private readonly IAdminRefreshTokenRepository _refreshTokens;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IRefreshTokenService _refreshService;
    private readonly JwtSettings _jwtSettings;
    private readonly IValidator<AdminLoginDto> _loginValidator;
    private readonly IValidator<AdminRefreshTokenDto> _refreshValidator;

    public AdminAuthService(
        IAdminRepository admins, IAdminRefreshTokenRepository refreshTokens,
        IUnitOfWork uow, IPasswordService passwords, IJwtTokenGenerator jwt,
        IRefreshTokenService refreshService, IOptions<JwtSettings> jwtSettings,
        IValidator<AdminLoginDto> loginValidator,
        IValidator<AdminRefreshTokenDto> refreshValidator)
    {
        _admins = admins; _refreshTokens = refreshTokens; _uow = uow;
        _passwords = passwords; _jwt = jwt; _refreshService = refreshService;
        _jwtSettings = jwtSettings.Value;
        _loginValidator = loginValidator; _refreshValidator = refreshValidator;
    }

    public async Task<AuthResultDto> LoginAsync(AdminLoginDto dto, CancellationToken ct = default)
    {
        dto = dto with { Email = NormalizeEmail(dto.Email) };
        await _loginValidator.ValidateAndThrowAsync(dto, ct);

        var admin = await _admins.GetByEmailAsync(dto.Email, ct);
        var passwordOk = _passwords.Verify(dto.Password, admin?.PasswordHash);

        if (admin is null || !admin.IsActive || !passwordOk)
            throw new InvalidCredentialsException();

        admin.LastLoginAtUtc = DateTime.UtcNow;
        var result = await IssueTokensAsync(admin, ct);
        await _uow.SaveChangesAsync(ct);
        return result;
    }

    public async Task<AuthResultDto> RefreshAsync(AdminRefreshTokenDto dto, CancellationToken ct = default)
    {
        dto = dto with { RefreshToken = (dto.RefreshToken ?? "").Trim() };
        await _refreshValidator.ValidateAndThrowAsync(dto, ct);

        var stored = await _refreshTokens.GetByHashAsync(_refreshService.Hash(dto.RefreshToken), ct);
        if (stored is null) throw new InvalidRefreshTokenException();

        var admin = stored.Admin;
        var now = DateTime.UtcNow;

        // Reuse of a revoked token: assume theft and end every session for this admin
        if (stored.RevokedAtUtc is not null)
        {
            admin.SecurityStamp = StampGenerator.New();
            await _refreshTokens.RevokeAllAsync(admin.Id, now, ct);
            await _uow.SaveChangesAsync(ct);
            throw new InvalidRefreshTokenException();
        }

        if (stored.ExpiresAtUtc <= now || !admin.IsActive)
            throw new InvalidRefreshTokenException();

        // Rotation: retire the old token and hand out a fresh pair
        stored.RevokedAtUtc = now;
        var result = await IssueTokensAsync(admin, ct);
        await _uow.SaveChangesAsync(ct);
        return result;
    }

    public async Task LogoutAsync(AdminRefreshTokenDto dto, CancellationToken ct = default)
    {
        dto = dto with { RefreshToken = (dto.RefreshToken ?? "").Trim() };
        await _refreshValidator.ValidateAndThrowAsync(dto, ct);

        var stored = await _refreshTokens.GetByHashAsync(_refreshService.Hash(dto.RefreshToken), ct);
        if (stored is null || stored.RevokedAtUtc is not null) return;

        stored.RevokedAtUtc = DateTime.UtcNow;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task LogoutAllAsync(Guid adminId, CancellationToken ct = default)
    {
        var admin = await _admins.GetByIdAsync(adminId, ct);
        if (admin is null) return;

        admin.SecurityStamp = StampGenerator.New();
        await _refreshTokens.RevokeAllAsync(admin.Id, DateTime.UtcNow, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private async Task<AuthResultDto> IssueTokensAsync(Admin admin, CancellationToken ct)
    {
        var access = _jwt.Generate(admin.Id, admin.Name, admin.Email,
                                   RoleNames.Admin, admin.SecurityStamp);

        var (token, hash) = _refreshService.Create();
        var expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);

        await _refreshTokens.AddAsync(new AdminRefreshToken
        {
            Id = Guid.NewGuid(),
            AdminId = admin.Id,
            TokenHash = hash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = expires
        }, ct);

        return new AuthResultDto(access.Token, access.ExpiresAtUtc, token, expires,
                                 admin.Name, RoleNames.Admin);
    }
}