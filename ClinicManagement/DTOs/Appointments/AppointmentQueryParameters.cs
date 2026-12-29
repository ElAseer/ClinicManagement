namespace ClinicManagement.DTOs.Appointments
{
    public class AppointmentQueryParameters
    {
        public int? DoctorId { get; set; }

        public DateOnly? Date { get; set; }
    }
}
