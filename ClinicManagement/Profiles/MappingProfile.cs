using AutoMapper;
using ClinicManagement.DTOs.Clinic;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            Clinic();
            Doctor();
        }

        private void Clinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

        private void Doctor()
        {
            CreateMap<Doctor, DoctorDto>()
                 .ForMember(dest => dest.ClinicName,
                    opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : string.Empty))
                .ForMember(dest => dest.Title,
                    opt => opt.MapFrom(src => src.Title.ToString()));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
