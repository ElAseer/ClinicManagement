using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagement.Repository.Classes
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly ClinicDbContext _dbContext;
        protected readonly DbSet<TEntity> _set;
        public GenaricRepository(ClinicDbContext dbContext)
        {
               _dbContext = dbContext;
            _set = dbContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

      

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetById(int id, CancellationToken ct = default)
        {
            return await _set.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }




        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await _set.AnyAsync(expression, ct);
        }
    }
}
