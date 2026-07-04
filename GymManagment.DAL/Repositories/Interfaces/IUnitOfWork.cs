using GymManagment.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        // Get Repos
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntitiy , new();


        // SaveChanges - Completed
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        // Sessions is part of unit of work 
        ISessionRepository SessionRepository { get;  }

        IMembershipRepository MembershipRepository { get; }
        IBookingRepository BookingRepository { get; }
    }
}
