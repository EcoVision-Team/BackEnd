using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Admins;

public class AdminForgotPasswordDtoValidator : AbstractValidator<AdminForgotPasswordDto>
{
    public AdminForgotPasswordDtoValidator() => RuleFor(x => x.Email).ValidEmail();
}