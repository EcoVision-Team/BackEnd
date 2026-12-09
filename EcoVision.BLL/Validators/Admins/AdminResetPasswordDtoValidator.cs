using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Admins;

public class AdminResetPasswordDtoValidator : AbstractValidator<AdminResetPasswordDto>
{
    public AdminResetPasswordDtoValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Token).ValidResetToken();
        RuleFor(x => x.NewPassword).StrongPassword();
        RuleFor(x => x.ConfirmNewPassword).Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
    }
}
