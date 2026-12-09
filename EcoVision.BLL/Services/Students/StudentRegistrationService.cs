using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Interfaces;
using EcoVision.BLL.Services.Common;
using EcoVision.DAL.Repositories.Students;
using EcoVision.DAL.UnitOfWorks;
using EcoVision.Models.Entities;
using FluentValidation;
using static EcoVision.BLL.Validators.Common.ValidatorExtensions;

namespace EcoVision.BLL.Services.Students;

public class StudentRegistrationService : IStudentRegistrationService
{
    private readonly IStudentRepository _students;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordService _passwords;
    private readonly IValidator<StudentRegisterDto> _validator;

    public StudentRegistrationService(IStudentRepository students, IUnitOfWork uow,
        IPasswordService passwords, IValidator<StudentRegisterDto> validator)
    { _students = students; _uow = uow; _passwords = passwords; _validator = validator; }

    public async Task RegisterAsync(StudentRegisterDto dto, CancellationToken ct = default)
    {
        // Clean the input first so validation and the DB see the same values
        dto = dto with { Name = NormalizeName(dto.Name), Email = NormalizeEmail(dto.Email) };
        await _validator.ValidateAndThrowAsync(dto, ct);

        if (await _students.EmailExistsAsync(dto.Email, ct))
            throw new ConflictException("Email is already registered.");

        await _students.AddAsync(new Student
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