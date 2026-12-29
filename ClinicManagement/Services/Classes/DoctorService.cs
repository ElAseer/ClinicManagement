using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exeptions;
using ClinicManagement.Repository.Classes;
using ClinicManagement.Repository.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;
        private readonly IClinicRepository _clinicRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public DoctorService(IDoctorRepository doctorRepository, IMapper mapper, IClinicRepository clinicRepository ,
            IAppointmentRepository appointmentRepository)
        {

            _doctorRepository = doctorRepository;
            _mapper = mapper;
            _clinicRepository = clinicRepository;
            _appointmentRepository = appointmentRepository;
        }



        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }
        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(dto.ClinicId, ct);
            if (clinic is null) return null;

            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor);

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);
            if (doctor is null) return false;

            var clinic = await _clinicRepository.GetById(dto.ClinicId, ct);
            if (clinic is null) return false;

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);

            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);
            if (doctor is null) return false;
            //
            if (await _appointmentRepository.AnyAsync(a =>
              a.DoctorId == id &&
              a.Status == AppointmentStatus.Scheduled &&
              a.StartTime > DateTime.UtcNow, ct))
            {
                throw new ConflictException("Cannot delete a doctor with upcoming appointments.");
            }
            await _doctorRepository.DeleteAsync(doctor, ct);
            return true;
        }

    }
}
