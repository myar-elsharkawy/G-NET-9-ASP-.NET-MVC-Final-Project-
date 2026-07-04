using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.WebAppContexts;

namespace GymManagment.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        private readonly Dictionary<string, object> _repositories = [];
        public UnitOfWork(AppDbContext dbContext , ISessionRepository sessionRepo , IMembershipRepository membershipRepo , IBookingRepository bookingRepo)
        {
            _dbContext = dbContext;
            SessionRepository = sessionRepo;
            MembershipRepository = membershipRepo;
            BookingRepository = bookingRepo;
        }

        public ISessionRepository SessionRepository {get;}
        public IBookingRepository BookingRepository { get; }
        public IMembershipRepository MembershipRepository { get; }
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntitiy, new()
        {
            // check if repo exist in the dictionary, if not create a new one and add it to the dictionary
            var typeName  = typeof(TEntity).Name;

            // if this name exist in the dictionary return the repo from the dictionary
            if (_repositories.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity>)value;


            // if not , create a new repo and add it to the dictionary and return it
            else {             
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories[typeName] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
