using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Students;

public class StudentRegisterDtoValidator : AbstractValidator<StudentRegisterDto>
{
    public StudentRegisterDtoValidator()
    {
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Passwords do not match.");
    }
}

