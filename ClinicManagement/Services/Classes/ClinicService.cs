using AutoMapper;
using ClinicManagement.DTOs.Clinic;
using ClinicManagement.Entities;
using ClinicManagement.Exeptions;
using ClinicManagement.Repository.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class ClinicService : IClinicService
    {

        private readonly IGenaricRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenaricRepository<Clinic> clinicRepository ,IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;

            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name)) 
            throw new ConflictException($"Clinic With Name {dto.Name} is already Exists");


            var clinic = _mapper.Map<Clinic>(dto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic is null) return false;

            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;

            return result;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetById(id, ct);

            if (clinic is null) return false;

            //Validation ?

            if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name && c.Id != id, ct))
                throw new ConflictException($"Clinic With Name {dto.Name} is already Exists");

            _mapper.Map(dto, clinic);

            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }
    }
}
