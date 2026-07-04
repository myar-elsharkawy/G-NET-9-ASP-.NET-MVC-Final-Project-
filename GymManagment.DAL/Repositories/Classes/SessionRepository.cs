using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.WebAppContexts;

namespace GymManagment.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session> , ISessionRepository
    {
        // db connection
        private readonly AppDbContext _dbContext; 
        public SessionRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> CountOfBookedSlots(int sessionId, CancellationToken ct = default)
        {
            return await _dbContext.Bookings.AsNoTracking().CountAsync(b => b.SessionId == sessionId );
        }

        public async Task<Session?> GetSessionByIdWithTrainerandCategory(int sessionId, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == sessionId);
        }

        public async Task<IEnumerable<Session>> GetSessionsWithTrainersAndCateogory(CancellationToken ct = default)
        {
            // Sessions + Trainers + Category

            var query = _dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category);
            return await query.ToListAsync();
        }
    }
}
