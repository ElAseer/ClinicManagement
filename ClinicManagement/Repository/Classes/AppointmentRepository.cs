using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repository.Classes
{
    public class AppointmentRepository : GenaricRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ClinicDbContext dbContext):base(dbContext)
        {
            
        }
        public Task<Appointment?> GetByIdWithDetailDetails(int id, CancellationToken ct = default)
        {
            return _set.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Clinic).FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(a => a.DoctorId == doctorId
                           && a.Status == AppointmentStatus.Scheduled
                           && a.StartTime < end
                           && start < a.EndTime, ct);
        }

        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query = _set.Include(a => a.Patient).Include(a => a.Doctor).ThenInclude(d => d.Clinic).AsNoTracking();

            if (doctorId is not null)
                query = query.Where(a => a.DoctorId == doctorId);

            if (date is not null)
            {
                var from = date.Value.ToDateTime(TimeOnly.MinValue);//00:00
                var to = from.AddDays(1);//00:00

                query = query.Where(a => a.StartTime >= from && a.StartTime < to);
            }

            return await query.OrderBy(a => a.StartTime).ToListAsync(ct);
        }

        public async Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return await _set.AnyAsync(a =>
                a.PatientId == patientId &&
                a.Status == AppointmentStatus.Scheduled &&
                a.StartTime < end &&
                a.EndTime > start, ct);
        }


        public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
        {
            return await _set.AsNoTracking()
                             .Include(a => a.Patient)
                             .Include(a => a.Doctor).ThenInclude(d => d.Clinic)
                             .Where(a => a.PatientId == patientId)
                             .ToListAsync(ct);
        }
    }
}
