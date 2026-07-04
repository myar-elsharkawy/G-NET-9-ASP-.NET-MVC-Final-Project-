using AutoMapper;
using GymManagment.BLL.Common;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Membership;
using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.BLL.Services.Classes
{
    public class MembershipService(IUnitOfWork unitOfWork , IMapper mapper) : IMembershipService
    {
        // Create Membership (Plan + Member)
        public async Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            // First check if the member exists
            var memberExist = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Id == model.MemberId, ct);
            if (!memberExist) return Result.NotFound("Member not found.");

            //Check if there are plans
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId, ct);
            if (plan == null) return Result.NotFound("Plan not found.");

            // check if the plan is active to be able to register member to plan
            if (!plan.IsActive) return Result.Fail("Plan not Active");

            // if active 
            var hasActive = await unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);

            // if member has active membership then we can't create it again
            if (hasActive) return Result.Fail("Member has active membership already");

            // Mapping
            var entity = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = DateTime.Now,
                EndDate = (model.StartDate ?? DateTime.Now).AddDays(plan.DurationDays) // each plan has start and end date 
            };

            // Add to database
            unitOfWork.MembershipRepository.AddAsync(entity);
            var result = await unitOfWork.SaveChangesAsync();
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create membership");

        }

        // Delete Membership
        public async Task<Result> DeleteMembershipAsync(int memberId, CancellationToken ct = default)
        {
            // we need to check if the membership exist and active
            var active = await unitOfWork.MembershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now, tracking: true, ct: ct) ;

            if (active == null) return Result.NotFound("Active membership not found for this member.");

            unitOfWork.MembershipRepository.DeleteAsync(active);
            var result = await unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to delete membership");
        }

        // Get All Memberships
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var membership = await unitOfWork.MembershipRepository.GetAllMembershipsWithMembersAndPlansAsync(m => m.EndDate > DateTime.Now, ct);
            return mapper.Map<IEnumerable<MembershipViewModel>>(membership);
        }


        // Drop Down Lists for Members and Plans
        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersFromDropDownAsync(CancellationToken ct = default)
        {
            var members = await unitOfWork.GetRepository<Member>().GetAllAsync(ct:ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansFromDropDownAsync(CancellationToken ct = default)
        {
            var plans = await unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
