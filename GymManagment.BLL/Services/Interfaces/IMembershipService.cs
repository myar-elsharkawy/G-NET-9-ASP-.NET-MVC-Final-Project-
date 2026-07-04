using GymManagment.BLL.Common;
using GymManagment.BLL.ViewModels.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IMembershipService
    {
        // First we need to display the viewModel
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task <IEnumerable<MemberSelectListViewModel>> GetAllMembersFromDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansFromDropDownAsync(CancellationToken ct = default);
        Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<Result> DeleteMembershipAsync(int memberId, CancellationToken ct = default);

    }
}
