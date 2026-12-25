using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repository.Interfaces;

namespace ClinicManagement.Repository.Classes
{
    public class ClinicRepository : GenaricRepository<Clinic> , IClinicRepository
    {
        public ClinicRepository(ClinicDbContext dbContext):base(dbContext)
        { 

        }
    }
}
