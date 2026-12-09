using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Students;

public class StudentRefreshTokenDtoValidator : AbstractValidator<StudentRefreshTokenDto>
{
    public StudentRefreshTokenDtoValidator() => RuleFor(x => x.RefreshToken).ValidRefreshToken();
}