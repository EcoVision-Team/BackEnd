using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Validators.Admins;
using EcoVision.BLL.Validators.Common;
using EcoVision.BLL.Validators.Students;

namespace EcoVision.BLL.Tests.Validators;

public class ValidatorTests
{
    private static readonly string ValidHex64 = new('a', 64);

    [Theory]
    [InlineData("  Ahmed   Hassan  ", "Ahmed Hassan")]
    [InlineData("Sara\t\nAli", "Sara Ali")]
    [InlineData(null, "")]
    public void NormalizeName_CollapsesWhitespaceAndTrims(string? input, string expected)
    {
        Assert.Equal(expected, ValidatorExtensions.NormalizeName(input));
    }

    [Theory]
    [InlineData("  Student@Example.COM  ", "student@example.com")]
    [InlineData(null, "")]
    public void NormalizeEmail_TrimsAndLowercases(string? input, string expected)
    {
        Assert.Equal(expected, ValidatorExtensions.NormalizeEmail(input));
    }

    [Fact]
    public void StudentRegisterValidator_AcceptsValidInput()
    {
        var validator = new StudentRegisterDtoValidator();
        var dto = new StudentRegisterDto("Ahmed Hassan", "ahmed@example.com", "Strong123", "Strong123");

        var result = validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("Ahmed", "ahmed@example.com", "Strong123", "Strong123")]         // single word / too short
    [InlineData("Ahmed 123", "ahmed@example.com", "Strong123", "Strong123")]     // digits in name
    [InlineData("Ahmed Hassan", "invalid-email", "Strong123", "Strong123")]      // invalid email
    [InlineData("Ahmed Hassan", "a@b", "Strong123", "Strong123")]                // host missing dot
    [InlineData("Ahmed Hassan", "ahmed@example.com", "weak", "weak")]            // weak password
    [InlineData("Ahmed Hassan", "ahmed@example.com", "Strong123", "Other123")]   // mismatched confirm
    public void StudentRegisterValidator_RejectsInvalidInput(
        string name, string email, string password, string confirm)
    {
        var validator = new StudentRegisterDtoValidator();
        var dto = new StudentRegisterDto(name, email, password, confirm);

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void StudentLoginValidator_AcceptsLegacyShortPasswordIfNonEmpty()
    {
        var validator = new StudentLoginDtoValidator();
        var result = validator.Validate(new StudentLoginDto("ahmed@example.com", "old"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void StudentRefreshTokenValidator_ValidatesHex64Format()
    {
        var validator = new StudentRefreshTokenDtoValidator();

        Assert.True(validator.Validate(new StudentRefreshTokenDto(ValidHex64)).IsValid);
        Assert.False(validator.Validate(new StudentRefreshTokenDto("not-a-hex-token")).IsValid);
    }

    [Fact]
    public void StudentResetPasswordValidator_ValidatesAllFields()
    {
        var validator = new StudentResetPasswordDtoValidator();

        var valid = new StudentResetPasswordDto("ahmed@example.com", ValidHex64, "NewPass123", "NewPass123");
        var badToken = new StudentResetPasswordDto("ahmed@example.com", "short", "NewPass123", "NewPass123");
        var mismatch = new StudentResetPasswordDto("ahmed@example.com", ValidHex64, "NewPass123", "DiffPass123");

        Assert.True(validator.Validate(valid).IsValid);
        Assert.False(validator.Validate(badToken).IsValid);
        Assert.False(validator.Validate(mismatch).IsValid);
    }

    [Fact]
    public void AdminValidators_ValidateCreateAndLoginDtos()
    {
        var createValidator = new AdminCreateDtoValidator();
        var loginValidator = new AdminLoginDtoValidator();

        Assert.True(createValidator.Validate(new AdminCreateDto("Admin User", "admin@example.com", "Strong123")).IsValid);
        Assert.False(createValidator.Validate(new AdminCreateDto("Admin", "admin@example.com", "Strong123")).IsValid);

        Assert.True(loginValidator.Validate(new AdminLoginDto("admin@example.com", "anypass")).IsValid);
        Assert.False(loginValidator.Validate(new AdminLoginDto("admin@example.com", "")).IsValid);
    }
}
