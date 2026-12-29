using AutoMapper;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Exeptions;
using ClinicManagement.Repository.Classes;
using ClinicManagement.Repository.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenaricRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepository;

        public PatientService(IGenaricRepository<Patient> patientRepository ,IMapper mapper ,IAppointmentRepository appointmentRepository)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
            _appointmentRepository = appointmentRepository;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<PatientDto>>(patient);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           var patient = await _patientRepository.GetById(id, ct);

            if(patient is  null) return null;

           return  _mapper.Map<PatientDto?>(patient);
        }
        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"A Patient with the Phone '{dto.Phone}' already exists.");

            var patient = _mapper.Map<Patient>(dto);

            await _patientRepository.AddAsync(patient, ct);

            return _mapper.Map<PatientDto>(patient);
        }

      

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return false;

            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, ct))
                throw new ConflictException($"A Patient with the Phone '{dto.Phone}' already exists.");

            _mapper.Map(dto, patient);

            await _patientRepository.UpdateAsync(patient, ct);

            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return false;

            // Checking for the existence of appointments for the patient
            if (await _appointmentRepository.AnyAsync(a => a.PatientId == id, ct))
                throw new ConflictException("Cannot delete a patient with existing appointments.");

            await _patientRepository.DeleteAsync(patient, ct);

            return true;
        }




    }
}
