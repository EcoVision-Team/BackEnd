using FluentValidation;
namespace EcoVision.BLL.Validators;
public sealed record RegistrationInput(string FullName,string Email,string Password,decimal WeightKg,int AgeYears,string City,bool EulaAccepted);
public sealed class RegistrationValidator:AbstractValidator<RegistrationInput> { public RegistrationValidator(){ RuleFor(x=>x.FullName).NotEmpty().MaximumLength(200); RuleFor(x=>x.Email).NotEmpty().EmailAddress(); RuleFor(x=>x.Password).MinimumLength(12).Matches("[A-Z]").Matches("[a-z]").Matches("[0-9]"); RuleFor(x=>x.WeightKg).InclusiveBetween(20,300); RuleFor(x=>x.AgeYears).InclusiveBetween(10,110); RuleFor(x=>x.City).NotEmpty().MaximumLength(100); RuleFor(x=>x.EulaAccepted).Equal(true); } }
public sealed record UploadInput(string Extension,long SizeBytes,int? DurationSeconds);
public sealed class UploadValidator:AbstractValidator<UploadInput> { public UploadValidator(){ RuleFor(x=>x).Must(x=>x.Extension.ToLowerInvariant() switch { ".jpg" or ".jpeg" or ".png" or ".webp"=>x.SizeBytes<=10*1024*1024,".mp4" or ".mov"=>x.SizeBytes<=50*1024*1024&&x.DurationSeconds is <=30&&x.DurationSeconds>0,_=>false }).WithMessage("Unsupported media type or upload exceeds configured limits."); } }
public sealed record MeterDeltaInput(decimal Delta);
public sealed class MeterDeltaValidator:AbstractValidator<MeterDeltaInput> { public MeterDeltaValidator()=>RuleFor(x=>x.Delta).GreaterThanOrEqualTo(0); }
