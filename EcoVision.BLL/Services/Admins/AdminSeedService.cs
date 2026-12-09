using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Services.Common;
using EcoVision.DAL.Repositories.Admins;
using EcoVision.DAL.UnitOfWorks;
using EcoVision.Models.Entities;
using FluentValidation;
using static EcoVision.BLL.Validators.Common.ValidatorExtensions;

namespace EcoVision.BLL.Services.Admins;

// Admins can't register themselves. The first one is created from configuration at startup.
public class AdminSeedService : IAdminSeedService
{
    private readonly IAdminRepository _admins;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IValidator<AdminCreateDto> _validator;

    public AdminSeedService(IAdminRepository admins, IUnitOfWork uow,
        IPasswordService passwords, IValidator<AdminCreateDto> validator)
    { _admins = admins; _uow = uow; _passwords = passwords; _validator = validator; }

    public async Task EnsureAdminExistsAsync(AdminCreateDto dto, CancellationToken ct = default)
    {
        dto = dto with { Name = NormalizeName(dto.Name), Email = NormalizeEmail(dto.Email) };
        await _validator.ValidateAndThrowAsync(dto, ct);

        // Safe to run on every startup: if the admin already exists we do nothing
        if (await _admins.EmailExistsAsync(dto.Email, ct)) return;

        await _admins.AddAsync(new Admin
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = _passwords.Hash(dto.Password),
            SecurityStamp = StampGenerator.New(),
            CreatedAtUtc = DateTime.UtcNow
        }, ct);

        await _uow.SaveChangesAsync(ct);
    }
}