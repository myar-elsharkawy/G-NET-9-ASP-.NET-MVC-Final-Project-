using GymManagment.BLL.Common;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        // GetAllMembers
        Task<Result<IEnumerable<MemberViewModel>>> GetAllAsync(CancellationToken ct = default);

        // Create Member
        Task<Result> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);

        // Details of a specific member
        Task<Result<MemberViewModel?>> GetMemberDetailsByIdAsync(int memberId , CancellationToken ct = default);

        // Get member with HealthRecord
        Task<Result<HealthRecordViewModel>> GetMemberHealthRecord(int memberId, CancellationToken ct = default);

        // Show Update Member Form
        Task<Result<MemberToUpdateViewModel>> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);

        // Update Member (update happened or not)
        Task<Result> UpdateMemberAsync(int id , MemberToUpdateViewModel model, CancellationToken ct = default);

        // Delete Member
        Task<Result> DeleteMemberAsync(int memberId, CancellationToken ct);
    }
}
