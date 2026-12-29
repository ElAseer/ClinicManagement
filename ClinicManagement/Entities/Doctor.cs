using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Entities
{
    public class Doctor : BaseEntity
    {

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public DoctorTitle Title { get; set; }

        public int YearsOfExperience { get; set; }

        // Foreign Key
        public int ClinicId { get; set; }

        // Navigation Property
        public Clinic Clinic { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = [];

    }


}
