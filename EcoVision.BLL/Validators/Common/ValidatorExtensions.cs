using System.Net.Mail;
using System.Text.RegularExpressions;
using EcoVision.Models.Constants;
using FluentValidation;

namespace EcoVision.BLL.Validators.Common;

// Shared rules and normalizers, so every validator and service treats input the same way.
public static class ValidatorExtensions
{
    // Letters only (any language), with single spaces between words.
    // The timeout protects us from regex denial-of-service on nasty input.
    private static readonly Regex NamePattern =
        new(@"^[\p{L}\p{M}]+( [\p{L}\p{M}]+)*$", RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));

    public static string NormalizeEmail(string? email)
        => (email ?? string.Empty).Trim().ToLowerInvariant();

    // Trims and collapses repeated whitespace into a single space
    public static string NormalizeName(string? name)
        => Regex.Replace((name ?? string.Empty).Trim(), @"\s+", " ");

    public static IRuleBuilderOptions<T, string> ValidName<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty()
               .MinimumLength(ValidationConstants.NameMinLength)
               .WithMessage($"Name must be at least {ValidationConstants.NameMinLength} characters.")
               .MaximumLength(ValidationConstants.NameMaxLength)
               .Must(n => n != null && NamePattern.IsMatch(n))
               .WithMessage("Name must contain letters only (no numbers or symbols).")
               // The name is already normalized (single spaces only), so a space means 2+ words
               .Must(n => n != null && n.Contains(' '))
               .WithMessage("Please enter at least your first and last name.");

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty()
               .MaximumLength(ValidationConstants.EmailMaxLength)
               .Must(e => e != null && BeRealEmailFormat(e))
               .WithMessage("Email format is not valid.");

    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty()
               .MinimumLength(ValidationConstants.PasswordMinLength)
               .WithMessage($"Password must be at least {ValidationConstants.PasswordMinLength} characters.")
               .MaximumLength(ValidationConstants.PasswordMaxLength)
               .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
               .Matches("[a-z]").WithMessage("Password must contain a lowercase letter.")
               .Matches("[0-9]").WithMessage("Password must contain a digit.");

    // Our tokens are always 32 random bytes written as 64 hex characters
    public static IRuleBuilderOptions<T, string> ValidResetToken<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty()
               .Matches("^[0-9a-fA-F]{64}$").WithMessage("Reset token is not valid.");

    public static IRuleBuilderOptions<T, string> ValidRefreshToken<T>(this IRuleBuilder<T, string> rule)
        => rule.NotEmpty()
               .Matches("^[0-9a-fA-F]{64}$").WithMessage("Refresh token is not valid.");

    // FluentValidation's built-in EmailAddress() accepts things like "a@b",
    // so we do a stricter check ourselves.
    private static bool BeRealEmailFormat(string email)
    {
        if (!MailAddress.TryCreate(email, out var addr)) return false;

        // Rejects inputs like "Name <a@b.com>" where the parsed address differs from the input
        if (addr.Address != email) return false;

        var host = addr.Host;
        return host.Contains('.') && !host.StartsWith('.') && !host.EndsWith('.');
    }
}