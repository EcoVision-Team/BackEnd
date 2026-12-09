using EcoVision.BLL.DTOs.Students;
using EcoVision.BLL.Validators.Common;
using FluentValidation;

namespace EcoVision.BLL.Validators.Students;

public class StudentForgotPasswordDtoValidator : AbstractValidator<StudentForgotPasswordDto>
{
    public StudentForgotPasswordDtoValidator() => RuleFor(x => x.Email).ValidEmail();
}