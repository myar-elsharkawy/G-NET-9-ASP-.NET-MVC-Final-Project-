using GymManagment.BLL.Common;
using GymManagment.BLL.ViewModels.Session;
using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        // Get All Sessions
        Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct);

        // Create Session
        Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct);

        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerFromDropDown(CancellationToken ct = default);
        Task<IEnumerable<CategorySelectViewModel>> GetCategoryFromDropDown(CancellationToken ct = default);

        // Session Details
        Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default);

        // Update Session
        Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int sessionId, CancellationToken ct = default);
        Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model , CancellationToken ct = default);

        // Delete
        Task<Result> DeleteSessionAsync(int sessionId, CancellationToken ct);
    }
}
