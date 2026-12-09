namespace EcoVision.Models.Entities;

public class Student
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;

    // Always stored lowercase and trimmed
    public string Email { get; set; } = null!;

    // Only the BCrypt hash is stored, never the plain password
    public string PasswordHash { get; set; } = null!;

    // Changes whenever we want every issued JWT for this user to stop working
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }

    // We keep the hash of the reset token, so a leaked DB can't be used to reset passwords
    public string? PasswordResetTokenHash { get; set; }
    public DateTime? PasswordResetTokenExpiresAtUtc { get; set; }
}