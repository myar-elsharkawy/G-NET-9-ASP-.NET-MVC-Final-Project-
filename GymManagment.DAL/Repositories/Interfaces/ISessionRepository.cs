using GymManagment.DAL.Models;
using Microsoft.Identity.Client.Extensions.Msal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        // Get all , get by ID , Add , delete , update
        public Task<IEnumerable<Session>> GetSessionsWithTrainersAndCateogory(CancellationToken ct);

        Task<int> CountOfBookedSlots(int sessionId, CancellationToken ct = default);

        // Get session with trainer and category for this id
        Task<Session?> GetSessionByIdWithTrainerandCategory(int sessionId , CancellationToken ct = default);
    }
}
