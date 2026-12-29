using ClinicManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs.Patients
{
    public class CreatePatientDto
    {
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
       
        public string? Email { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; } 
    }
}
