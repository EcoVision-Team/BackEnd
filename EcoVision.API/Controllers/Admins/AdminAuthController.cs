using System.Security.Claims;
using EcoVision.API.DTOs.Admins;
using EcoVision.API.DTOs.Common;
using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.DTOs.Common;
using EcoVision.BLL.Interfaces;
using EcoVision.Models.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EcoVision.API.Controllers.Admins;

// No register endpoint here on purpose. Admin accounts are seeded, not self-created.
[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController : ControllerBase
{
    private readonly IAdminAuthService _auth;
    private readonly IAdminPasswordService _password;

    public AdminAuthController(IAdminAuthService auth, IAdminPasswordService password)
    { _auth = auth; _password = password; }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> Login(AdminLoginRequest r, CancellationToken ct)
        => Ok(ToResponse(await _auth.LoginAsync(new AdminLoginDto(r.Email, r.Password), ct)));

    [HttpPost("refresh")]
    [EnableRateLimiting("token")]
    public async Task<ActionResult<AuthResponse>> Refresh(AdminRefreshTokenRequest r, CancellationToken ct)
        => Ok(ToResponse(await _auth.RefreshAsync(new AdminRefreshTokenDto(r.RefreshToken), ct)));

    [HttpPost("logout")]
    [EnableRateLimiting("token")]
    public async Task<IActionResult> Logout(AdminRefreshTokenRequest r, CancellationToken ct)
    {
        await _auth.LogoutAsync(new AdminRefreshTokenDto(r.RefreshToken), ct);
        return NoContent();
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("logout-all")]
    public async Task<IActionResult> LogoutAll(CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) return Unauthorized();
        await _auth.LogoutAllAsync(id, ct);
        return NoContent();
    }

    [HttpPost("forgot-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword(AdminForgotPasswordRequest r, CancellationToken ct)
    {
        await _password.ForgotPasswordAsync(new AdminForgotPasswordDto(r.Email), ct);
        return Ok(new { message = "If the email is registered, a reset link has been sent." });
    }

    [HttpPost("reset-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword(AdminResetPasswordRequest r, CancellationToken ct)
    {
        await _password.ResetPasswordAsync(
            new AdminResetPasswordDto(r.Email, r.Token, r.NewPassword, r.ConfirmNewPassword), ct);
        return Ok(new { message = "Password has been reset successfully." });
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet("ping")]
    public IActionResult Ping() => Ok("Hello admin");

    private static AuthResponse ToResponse(AuthResultDto x) =>
        new(x.AccessToken, x.AccessTokenExpiresAtUtc, x.RefreshToken, x.RefreshTokenExpiresAtUtc, x.Name, x.Role);
}