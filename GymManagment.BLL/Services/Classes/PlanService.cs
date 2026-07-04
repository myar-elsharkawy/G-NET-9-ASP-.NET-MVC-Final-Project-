using AutoMapper;
using GymManagment.BLL.Common;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Plan;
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
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<PlanViewModel>>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            if (!plans.Any()) return Result<IEnumerable<PlanViewModel>>.NotFound("No Plans Found");

            
            //List<PlanViewModel> planVM = new List<PlanViewModel>();

            //foreach (var plan in plans)
            //{
            //    var planViewModel = new PlanViewModel
            //    {
            //        Id = plan.Id,
            //        Name = plan.Name,
            //        Description=plan.Description,
            //        DurationDays = plan.DurationDays,
            //        Price = plan.Price,
            //        IsActive = plan.IsActive,
            //    };
            //    planVM.Add(planViewModel);
            //}
            var mapped = _mapper.Map<IEnumerable<PlanViewModel>>(plans);
            return Result<IEnumerable<PlanViewModel>>.Ok(mapped);
        }

        public async Task<Result<PlanViewModel?>> GetPlanDetailsByIdAsync(int planId, CancellationToken ct = default)
        {
 
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan == null) return Result<PlanViewModel?>.NotFound("The Plan Is Not Found");


            //var model = new PlanViewModel
            //{
            //    Id = plan.Id,
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price,
            //    IsActive = plan.IsActive
            //};
            
            // I need Validation for the realtionship of plans and memebership i think

            var mapped = _mapper.Map<PlanViewModel>(plan);
            return Result<PlanViewModel?>.Ok(mapped);   
        }
        
        public async Task<Result<UpdatePlanViewModel>> GetPlanToUpdateAsync(int planId, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan == null) return Result<UpdatePlanViewModel>.NotFound("No Plans Found");

            var mapped = _mapper.Map<UpdatePlanViewModel>(plan);
            return Result<UpdatePlanViewModel>.Ok(mapped);
            //    new UpdatePlanViewModel()
            //{
            //    PlanName = plan.Name,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price,
            //    Description = plan.Description

            //};
        }

        public async Task<Result> UpdatePlanAsync(int planId, UpdatePlanViewModel model , CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan == null) return Result.NotFound("No Plans Found");

            var hasActiveMemberships = await _unitOfWork.GetRepository<Membership>().AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships) return Result.Validation("Can't Update Plan");

            //plan.Description = model.Description;
            //plan.Price = model.Price;
            //plan.DurationDays = model.DurationDays;

            _mapper.Map<Plan>(model);

            _unitOfWork.GetRepository<Plan>().UpdateAsync(plan);
             var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? Result.Ok() : Result.Fail("Can't Update Plan ");
        }
    }
}
