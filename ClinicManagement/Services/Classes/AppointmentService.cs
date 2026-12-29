using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exeptions;
using ClinicManagement.Repository.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {

        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenaricRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointmentRepository, IDoctorRepository doctorRepository,
            IGenaricRepository<Patient> patientRepository,
            IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
        }
        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetById(id, ct);

            if (appointment is null) return false;

            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"The Appointment is already {appointment.Status} and can not be cancelled");

            if (appointment.StartTime <= DateTime.Now)
                throw new ConflictException("The Appointment has already started and can not be cancelled");

            appointment.Status = AppointmentStatus.Cancelled;

            await _appointmentRepository.UpdateAsync(appointment, ct);

            return true;
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(dto.DoctorId, ct)
             ?? throw new BadRequestException($"Doctor {dto.DoctorId} does not exists");

            if (!await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, ct))
                throw new BadRequestException($"Patient {dto.PatientId} does not exists");

            if (!doctor.Clinic.IsActive)
                throw new ConflictException($"Clinic '{doctor.Clinic.Name}' is inactive and can not take new bookings");

            var end = dto.StartTime.AddMinutes(dto.DurationMinutes);

            if (await _appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))
                throw new ConflictException("the doctor already has an appointment as this time");

            if (await _appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct))
                throw new ConflictException("Patient already has an overlapping scheduled appointment.");

            var appointment = _mapper.Map<Appointment>(dto);

            await _appointmentRepository.AddAsync(appointment, ct);

            return _mapper.Map<AppointmentDto>(await _appointmentRepository.GetByIdWithDetailDetails(appointment.Id, ct));
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdWithDetailDetails(id, ct);

            if (appointment is null) return null;

            return _mapper.Map<AppointmentDto>(appointment);
        }

        public async Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.SearchAsync(query.DoctorId, query.Date, ct);

            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }


        public async Task<IEnumerable<AppointmentDto>?> GetByPatientIdAsync(int patientId, CancellationToken ct = default)
        {
            var exists = await _patientRepository.AnyAsync(p => p.Id == patientId, ct);
            if (!exists) return null;

            var appointments = await _appointmentRepository.GetByPatientIdAsync(patientId, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
    }
}
