namespace EcoVision.BLL.Settings;

public class PasswordResetSettings
{
    public const string SectionName = "PasswordReset";

    // Frontend pages the reset link should point to (one per role)
    public string StudentFrontendUrl { get; set; } = null!;
    public string AdminFrontendUrl { get; set; } = null!;

    public int TokenExpiryMinutes { get; set; } = 30;
}