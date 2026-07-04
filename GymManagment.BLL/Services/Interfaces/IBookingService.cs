using GymManagment.BLL.Common;
using GymManagment.BLL.ViewModels.Booking;
using GymManagment.BLL.ViewModels.Membership;
using GymManagment.BLL.ViewModels.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IBookingService
    {
        //First bind with other VM

        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingBySessionIdAsync(int sessionId,CancellationToken ct = default);
        Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOnGoingBySessionIdAsync(int sessionId, CancellationToken ct = default);
        Task<Result> CreateNewBookingAsync(CreateBookingViewModel model, CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberFromDropDownAsync(int sessionId, CancellationToken ct = default);
        Task<Result> CancelBookingAsync(int memberId , int sessionId, CancellationToken ct = default);
        Task<Result> MarkAttendedAsync (int memberId, int  sessionId, CancellationToken ct = default);

    }
}
