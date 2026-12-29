using ClinicManagement.Entities;

namespace ClinicManagement.Repository.Interfaces
{
    public interface IAppointmentRepository : IGenaricRepository<Appointment>
    {

        Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);

        Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);

        Task<Appointment?> GetByIdWithDetailDetails(int id, CancellationToken ct = default);

        Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default);

        Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default);
    }
}
