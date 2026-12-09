using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Students;

public class StudentResetPasswordDtoValidator : AbstractValidator<StudentResetPasswordDto>
{
    public StudentResetPasswordDtoValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Token).ValidResetToken();
        RuleFor(x => x.NewPassword).StrongPassword();
        RuleFor(x => x.ConfirmNewPassword).Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
    }
}
