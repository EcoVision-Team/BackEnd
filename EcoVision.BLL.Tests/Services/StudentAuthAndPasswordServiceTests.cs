using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Services.Common;
using EcoVision.BLL.Services.Students;
using EcoVision.BLL.Settings;
using EcoVision.BLL.Tests.Fakes;
using EcoVision.BLL.Validators.Students;
using EcoVision.Models.Constants;
using EcoVision.Models.Entities;
using Microsoft.Extensions.Options;

namespace EcoVision.BLL.Tests.Services;

public class StudentAuthAndPasswordServiceTests
{
    private static JwtSettings CreateJwtSettings() => new()
    {
        Key = "super-secret-testing-signing-key-32-chars",
        Issuer = "EcoVision",
        Audience = "EcoVision.Clients",
        ExpiryMinutes = 15,
        RefreshTokenExpiryDays = 7
    };

    private static PasswordResetSettings CreateResetSettings() => new()
    {
        StudentFrontendUrl = "https://localhost:3000/student/reset-password",
        AdminFrontendUrl = "https://localhost:3000/admin/reset-password",
        TokenExpiryMinutes = 30
    };

    [Fact]
    public async Task LoginAsync_SucceedsAndStoresHashedRefreshToken()
    {
        var students = new FakeStudentRepository();
        var refreshTokens = new FakeStudentRefreshTokenRepository();
        var uow = new FakeUnitOfWork();
        var passwords = new FakePasswordService();
        var jwtSettings = CreateJwtSettings();

        students.Students.Add(new Student
        {
            Id = Guid.NewGuid(),
            Name = "Ahmed Hassan",
            Email = "ahmed@example.com",
            PasswordHash = passwords.Hash("Strong123"),
            IsActive = true
        });

        var refreshService = new RefreshTokenService();
        var authService = new StudentAuthService(
            students,
            refreshTokens,
            uow,
            passwords,
            new JwtTokenGenerator(Options.Create(jwtSettings)),
            refreshService,
            Options.Create(jwtSettings),
            new StudentLoginDtoValidator(),
            new StudentRefreshTokenDtoValidator());

        var result = await authService.LoginAsync(new StudentLoginDto("  AHMED@example.com ", "Strong123"));

        Assert.Equal("Ahmed Hassan", result.Name);
        Assert.Equal(RoleNames.Student, result.Role);
        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));

        var stored = Assert.Single(refreshTokens.Tokens);
        Assert.Equal(refreshService.Hash(result.RefreshToken), stored.TokenHash);
        Assert.Equal(1, uow.SaveChangesCallCount);
    }

    [Fact]
    public async Task LoginAsync_ThrowsInvalidCredentialsForInactiveStudent()
    {
        var students = new FakeStudentRepository();
        var passwords = new FakePasswordService();

        students.Students.Add(new Student
        {
            Id = Guid.NewGuid(),
            Name = "Ahmed Hassan",
            Email = "ahmed@example.com",
            PasswordHash = passwords.Hash("Strong123"),
            IsActive = false
        });

        var jwtSettings = CreateJwtSettings();
        var authService = new StudentAuthService(
            students,
            new FakeStudentRefreshTokenRepository(),
            new FakeUnitOfWork(),
            passwords,
            new JwtTokenGenerator(Options.Create(jwtSettings)),
            new RefreshTokenService(),
            Options.Create(jwtSettings),
            new StudentLoginDtoValidator(),
            new StudentRefreshTokenDtoValidator());

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            authService.LoginAsync(new StudentLoginDto("ahmed@example.com", "Strong123")));
    }

    [Fact]
    public async Task RefreshAsync_RevokesAllAndRotatesStampWhenRevokedTokenReused()
    {
        var students = new FakeStudentRepository();
        var refreshTokens = new FakeStudentRefreshTokenRepository();
        var uow = new FakeUnitOfWork();
        var refreshService = new RefreshTokenService();
        var jwtSettings = CreateJwtSettings();

        var student = new Student
        {
            Id = Guid.NewGuid(),
            Name = "Ahmed Hassan",
            Email = "ahmed@example.com",
            PasswordHash = "hashed::Strong123",
            SecurityStamp = "original-stamp",
            IsActive = true
        };
        students.Students.Add(student);

        var (reusedRaw, reusedHash) = refreshService.Create();
        var (_, activeHash) = refreshService.Create();

        refreshTokens.Tokens.Add(new StudentRefreshToken
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            Student = student,
            TokenHash = reusedHash,
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-10),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            RevokedAtUtc = DateTime.UtcNow.AddMinutes(-5)
        });
        refreshTokens.Tokens.Add(new StudentRefreshToken
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            Student = student,
            TokenHash = activeHash,
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-4),
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            RevokedAtUtc = null
        });

        var authService = new StudentAuthService(
            students,
            refreshTokens,
            uow,
            new FakePasswordService(),
            new JwtTokenGenerator(Options.Create(jwtSettings)),
            refreshService,
            Options.Create(jwtSettings),
            new StudentLoginDtoValidator(),
            new StudentRefreshTokenDtoValidator());

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() =>
            authService.RefreshAsync(new StudentRefreshTokenDto(reusedRaw)));

        Assert.NotEqual("original-stamp", student.SecurityStamp);
        Assert.All(refreshTokens.Tokens, t => Assert.NotNull(t.RevokedAtUtc));
        Assert.Equal(1, uow.SaveChangesCallCount);
    }

    [Fact]
    public async Task ForgotAndResetPassword_IssuesTokenAndInvalidatesExistingSessions()
    {
        var students = new FakeStudentRepository();
        var refreshTokens = new FakeStudentRefreshTokenRepository();
        var uow = new FakeUnitOfWork();
        var passwords = new FakePasswordService();
        var resetTokens = new ResetTokenService();
        var emailSender = new FakeEmailSender();

        var student = new Student
        {
            Id = Guid.NewGuid(),
            Name = "Ahmed Hassan",
            Email = "ahmed@example.com",
            PasswordHash = passwords.Hash("OldPass123"),
            SecurityStamp = "old-stamp",
            IsActive = true
        };
        students.Students.Add(student);

        refreshTokens.Tokens.Add(new StudentRefreshToken
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            Student = student,
            TokenHash = "active-session-hash",
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
        });

        var service = new StudentPasswordService(
            students,
            refreshTokens,
            uow,
            passwords,
            resetTokens,
            emailSender,
            Options.Create(CreateResetSettings()),
            new StudentForgotPasswordDtoValidator(),
            new StudentResetPasswordDtoValidator());

        await service.ForgotPasswordAsync(new StudentForgotPasswordDto("ahmed@example.com"));

        var sent = Assert.Single(emailSender.SentEmails);
        var token = sent.ResetLink.Split("token=")[1];

        await service.ResetPasswordAsync(new StudentResetPasswordDto(
            "ahmed@example.com",
            token,
            "NewStrong123",
            "NewStrong123"));

        Assert.Equal("hashed::NewStrong123", student.PasswordHash);
        Assert.Null(student.PasswordResetTokenHash);
        Assert.Null(student.PasswordResetTokenExpiresAtUtc);
        Assert.NotEqual("old-stamp", student.SecurityStamp);
        Assert.All(refreshTokens.Tokens, t => Assert.NotNull(t.RevokedAtUtc));
    }

    [Fact]
    public async Task TokenStampValidator_ValidatesActiveUserAndMatchingStamp()
    {
        var students = new FakeStudentRepository();
        var admins = new FakeAdminRepository();

        var student = new Student
        {
            Id = Guid.NewGuid(),
            Name = "Ahmed Hassan",
            Email = "ahmed@example.com",
            PasswordHash = "hash",
            SecurityStamp = "stamp-123",
            IsActive = true
        };
        students.Students.Add(student);

        var validator = new TokenStampValidator(students, admins);

        Assert.True(await validator.IsValidAsync(RoleNames.Student, student.Id.ToString(), "stamp-123"));
        Assert.False(await validator.IsValidAsync(RoleNames.Student, student.Id.ToString(), "wrong-stamp"));
        Assert.False(await validator.IsValidAsync(RoleNames.Admin, student.Id.ToString(), "stamp-123"));
        Assert.False(await validator.IsValidAsync(RoleNames.Student, "not-a-guid", "stamp-123"));
    }
}
