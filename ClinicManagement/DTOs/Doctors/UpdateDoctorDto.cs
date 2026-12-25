using ClinicManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs.Doctors
{
    public class UpdateDoctorDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        public DoctorTitle Title { get; set; }

        [Required]
        [Range(0, 100)]
        public int YearsOfExperience { get; set; }

        [Required]
        public int ClinicId { get; set; }
    }
}
