namespace EcoVision.Models.Entities;

public class StudentRefreshToken
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    // SHA-256 of the token. The raw token only ever exists on the client.
    public string TokenHash { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }

    // Set when the token is used (rotation), logged out, or revoked
    public DateTime? RevokedAtUtc { get; set; }

    // Prevents two concurrent requests from consuming the same refresh token.
    public byte[] RowVersion { get; set; } = [];
}
