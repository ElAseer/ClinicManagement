using ClinicManagement.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Validator.Patients
{
    public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
    {
        public CreatePatientDtoValidator()
        {
            RuleFor(p => p.FullName).NotEmpty().Length(3, 100);

            RuleFor(p => p.Phone).NotEmpty().Matches(@"^(010|011|012|015)\d{8}$")
                                 .WithMessage("Enter a valid Egyptian Mobile Number");

            RuleFor(p => p.Email).EmailAddress().MaximumLength(100).When(p => !string.IsNullOrWhiteSpace(p.Email));

            RuleFor(p => p.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("Date of birth can not be in the future");

            RuleFor(p => p.Gender).IsInEnum();

        }
    }
}
