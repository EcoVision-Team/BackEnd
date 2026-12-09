using System.Security.Cryptography;
using System.Text;
using EcoVision.BLL.Interfaces;
using EcoVision.DAL.Repositories.Admins;
using EcoVision.DAL.Repositories.Students;
using EcoVision.Models.Constants;

namespace EcoVision.BLL.Services.Common;

// Runs after the JWT signature is verified. It lets us kill tokens early
// (password reset, logout-all, deactivated account) instead of waiting for expiry.
public class TokenStampValidator : ITokenStampValidator
{
    private readonly IStudentRepository _students;
    private readonly IAdminRepository _admins;

    public TokenStampValidator(IStudentRepository students, IAdminRepository admins)
    { _students = students; _admins = admins; }

    public async Task<bool> IsValidAsync(string? role, string? userId, string? stamp, CancellationToken ct = default)
    {
        if (!Guid.TryParse(userId, out var id) || string.IsNullOrEmpty(stamp)) return false;

        // The role claim decides which table to look in
        if (role == RoleNames.Student)
        {
            var s = await _students.GetByIdAsync(id, ct);
            return s is { IsActive: true } && SameStamp(s.SecurityStamp, stamp);
        }

        if (role == RoleNames.Admin)
        {
            var a = await _admins.GetByIdAsync(id, ct);
            return a is { IsActive: true } && SameStamp(a.SecurityStamp, stamp);
        }

        return false;
    }

    private static bool SameStamp(string a, string b)
        => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}