using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Validators.Common;
using EcoVision.Models.Constants;
using FluentValidation;

namespace EcoVision.BLL.Validators.Students;

public class StudentLoginDtoValidator : AbstractValidator<StudentLoginDto>
{
    public StudentLoginDtoValidator()
    {
        RuleFor(x => x.Email).ValidEmail();

        // No strength rules on login (old passwords may predate them),
        // we only check that it isn't empty or absurdly long.
        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Password is required.")
            .MaximumLength(ValidationConstants.PasswordMaxLength)
            .WithMessage($"Password must not exceed {ValidationConstants.PasswordMaxLength} characters.");
    }
}