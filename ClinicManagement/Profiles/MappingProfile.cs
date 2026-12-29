using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Clinic;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            Clinic();
            Doctor();
            Patient();
            Appointment();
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

        private void Patient()
        {

            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }

        private void Appointment()
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Doctor.Clinic.Name))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FullName));


            CreateMap<CreateAppointmentDto,Appointment>()
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)));
        }
    }
}
