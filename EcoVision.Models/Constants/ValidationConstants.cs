namespace EcoVision.Models.Constants;

public static class ValidationConstants
{
    public const int NameMinLength = 7;
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 128;
    public const int PasswordHashMaxLength = 100;
    public const int ResetTokenHashLength = 64;
    public const int RefreshTokenHashLength = 64;
    public const int SecurityStampLength = 32;
}
