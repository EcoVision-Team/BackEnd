using EcoVision.BLL.DTOs.Students;

namespace EcoVision.BLL.Interfaces;

public interface IStudentRegistrationService
{
    Task RegisterAsync(StudentRegisterDto dto, CancellationToken ct = default);
}
