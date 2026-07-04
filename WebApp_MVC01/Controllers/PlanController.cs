using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Plan;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp_MVC01.Models;
using WebApp_MVC01.WebAppContexts;

namespace WebApp_MVC01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }


        // Actions
        //------------------------
        // Here we get all the plans
        // Get : BaseURL/Plan/Index -> when writing -> this show all plans
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planService.GetAllAsync(ct : ct); // pass by name
            return View(plans.value);
        }

        // GET : BaseURL/Plan/Details/{id}
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var plan = await _planService.GetPlanDetailsByIdAsync(id , ct);
            if (plan == null)
                return RedirectToAction(nameof(Index));

            return View(plan.value);

        }

        // Show Edit Form
        [HttpGet]
        public async Task<IActionResult> GetPlanToUpdate(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan.value);
        }

        // Update Plan
        [HttpPost]
        public async Task<IActionResult> UpdatePlan([FromRoute] int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _planService.UpdatePlanAsync(id, model, ct);
            if (result.success)
                TempData["SuccessMessage"] = "Plan Updated Sucessfully";
            else
                TempData["ErrorMessage"] = "Plan Failed to be Updated";

            return RedirectToAction(nameof(Index));
        }
        // ???
        //public async Task<IActionResult> Activate(int id , CancellationToken ct)
        //{
        //    var plan = await _planService.GetPlanDetailsByIdAsync(id , ct:ct);

        //    if (plan is null)
        //        return NotFound();

        //    plan.IsActive = true;

        //    await _planService.UpdatePlanAsync(plan);

        //    TempData["SuccessMessage"] = "Plan activated successfully.";

        //    return RedirectToAction(nameof(Index));
        //}

        //public async Task<IActionResult> Deactivate(int id ,CancellationToken ct)
        //{
        //    var plan = await _planService.GetPlanDetailsByIdAsync(id);

        //    if (plan is null)
        //        return NotFound();

        //    plan.IsActive = false;

        //    await _planService.UpdatePlanAsync(plan);

        //    TempData["SuccessMessage"] = "Plan deactivated successfully.";

        //    return RedirectToAction(nameof(Index));
        //}
    }
}
