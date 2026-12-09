using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Validators.Common;
using EcoVision.Models.Constants;
using FluentValidation;

namespace EcoVision.BLL.Validators.Admins;

public class AdminLoginDtoValidator : AbstractValidator<AdminLoginDto>
{
    public AdminLoginDtoValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).NotEmpty().MaximumLength(ValidationConstants.PasswordMaxLength);
    }
}
