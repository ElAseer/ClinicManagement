using ClinicManagement.DTOs.Appointments;

namespace ClinicManagement.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default);

        Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);

        Task<bool> CancelAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<AppointmentDto>?> GetByPatientIdAsync(int patientId, CancellationToken ct = default);
    }
}
