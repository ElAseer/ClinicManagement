using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repository.Classes
{
    public class DoctorRepository : GenaricRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext):base(dbContext) 
        {
                
        }
        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().Include(d=>d.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _set.AsNoTracking().Include(d => d.Clinic).FirstOrDefaultAsync(d=>d.Id == id, ct);
        }
    }
}
