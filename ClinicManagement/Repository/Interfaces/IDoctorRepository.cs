using ClinicManagement.Entities;

namespace ClinicManagement.Repository.Interfaces
{
    public interface IDoctorRepository : IGenaricRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync (CancellationToken ct = default);


        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);

    }
}
