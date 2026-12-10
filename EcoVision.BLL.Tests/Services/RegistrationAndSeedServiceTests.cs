using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Exceptions;
using EcoVision.BLL.Services.Admins;
using EcoVision.BLL.Services.Students;
using EcoVision.BLL.Tests.Fakes;
using EcoVision.BLL.Validators.Admins;
using EcoVision.BLL.Validators.Students;
using EcoVision.Models.Entities;
using FluentValidation;

namespace EcoVision.BLL.Tests.Services;

public class RegistrationAndSeedServiceTests
{
    [Fact]
    public async Task RegisterAsync_NormalizesAndPersistsNewStudent()
    {
        var students = new FakeStudentRepository();
        var uow = new FakeUnitOfWork();
        var passwords = new FakePasswordService();
        var service = new StudentRegistrationService(students, uow, passwords, new StudentRegisterDtoValidator());

        await service.RegisterAsync(new StudentRegisterDto(
            "  Ahmed   Hassan ",
            "  Ahmed.Hassan@Example.COM ",
            "Strong123",
            "Strong123"));

        var saved = Assert.Single(students.Students);
        Assert.Equal("Ahmed Hassan", saved.Name);
        Assert.Equal("ahmed.hassan@example.com", saved.Email);
        Assert.Equal("hashed::Strong123", saved.PasswordHash);
        Assert.False(string.IsNullOrWhiteSpace(saved.SecurityStamp));
        Assert.Equal(1, uow.SaveChangesCallCount);
    }

    [Fact]
    public async Task RegisterAsync_ThrowsConflictWhenEmailAlreadyExists()
    {
        var students = new FakeStudentRepository();
        students.Students.Add(new Student
        {
            Id = Guid.NewGuid(),
            Name = "Existing Student",
            Email = "ahmed@example.com",
            PasswordHash = "hashed::Strong123"
        });

        var uow = new FakeUnitOfWork();
        var service = new StudentRegistrationService(
            students, uow, new FakePasswordService(), new StudentRegisterDtoValidator());

        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(
            new StudentRegisterDto("Ahmed Hassan", "AHMED@example.com", "Strong123", "Strong123")));

        Assert.Equal(0, uow.SaveChangesCallCount);
    }

    [Fact]
    public async Task RegisterAsync_ThrowsValidationExceptionOnInvalidDto()
    {
        var service = new StudentRegistrationService(
            new FakeStudentRepository(),
            new FakeUnitOfWork(),
            new FakePasswordService(),
            new StudentRegisterDtoValidator());

        await Assert.ThrowsAsync<ValidationException>(() => service.RegisterAsync(
            new StudentRegisterDto("Bad", "not-an-email", "weak", "mismatch")));
    }

    [Fact]
    public async Task EnsureAdminExistsAsync_SeedsOnceAndSkipsDuplicates()
    {
        var admins = new FakeAdminRepository();
        var uow = new FakeUnitOfWork();
        var service = new AdminSeedService(admins, uow, new FakePasswordService(), new AdminCreateDtoValidator());

        var dto = new AdminCreateDto("  System   Admin ", "ADMIN@Example.com", "Strong123");

        await service.EnsureAdminExistsAsync(dto);
        await service.EnsureAdminExistsAsync(dto);

        var seeded = Assert.Single(admins.Admins);
        Assert.Equal("System Admin", seeded.Name);
        Assert.Equal("admin@example.com", seeded.Email);
        Assert.Equal(1, uow.SaveChangesCallCount);
    }
}
