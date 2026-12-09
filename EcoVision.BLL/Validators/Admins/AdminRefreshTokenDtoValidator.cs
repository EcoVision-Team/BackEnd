// AdminRefreshTokenDtoValidator.cs
using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Admins;

public class AdminRefreshTokenDtoValidator : AbstractValidator<AdminRefreshTokenDto>
{
    public AdminRefreshTokenDtoValidator() => RuleFor(x => x.RefreshToken).ValidRefreshToken();
}