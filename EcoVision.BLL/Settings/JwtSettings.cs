namespace EcoVision.BLL.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    // The signing key comes from user-secrets / environment variables, never from appsettings.json
    public string Key { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;

    // Access tokens are short-lived on purpose; refresh tokens do the long-term work
    public int ExpiryMinutes { get; set; } = 15;
    public int RefreshTokenExpiryDays { get; set; } = 7;
}