using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.WebAppContexts;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymManagment.DAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntitiy, new()
    {
        // we need first database connection
        private readonly AppDbContext _appDbContext;
        private readonly DbSet<TEntity> _set;
        public GenericRepository(AppDbContext appDbContext)
        {
            // register the service
            _appDbContext = appDbContext;
            _set = _appDbContext.Set<TEntity>(); // Table in Database
        }
        public async void AddAsync(TEntity entity)
        {
           _set.Add(entity);
            //return await _appDbContext.SaveChangesAsync();
        }

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return _set.AsNoTracking().AnyAsync(predicate, ct);
        }

        public async void DeleteAsync(TEntity entity)
        {
            _set.Remove(entity);
           // return await _appDbContext.SaveChangesAsync();

        }

        public Task<TEntity> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _set : _set.AsNoTracking();
            return query.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _set : _set.AsNoTracking();
            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _set.FindAsync(id, ct);
        

        public async void UpdateAsync(TEntity entity)
        {
            _set.Update(entity);
           // return await _appDbContext.SaveChangesAsync();
        }
    }
}
