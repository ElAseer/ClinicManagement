using ClinicManagement.DTOs.Appointments;
using FluentValidation;

namespace ClinicManagement.Validator.Appointments
{
    public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDto>
    {
        private static readonly int[] AllowedDurations = [15, 30, 45, 60];

        public CreateAppointmentValidator()
        {
            RuleFor(a => a.PatientId).GreaterThan(0);
            RuleFor(a => a.DoctorId).GreaterThan(0);

            RuleFor(a => a.StartTime).GreaterThan(_ => DateTime.Now)
                                     .WithMessage("the Appointment Must Start in the future.");

            RuleFor(a => a.DurationMinutes).Must(d => AllowedDurations.Contains(d))
                                           .WithMessage("The Duration must be 15,30,45 or 60 minutes.");
        }
    }
}
