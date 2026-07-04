using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp_MVC01.Controllers
{
    [Authorize]
    public class MembershipController(IMembershipService _membershipService) : Controller
    {
        // Get Membership page
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _membershipService.GetAllMembershipsAsync(ct));

        // Create Membership 
        [HttpGet]
        public async Task<IActionResult> Create (CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            // Validate first then show drop down list
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);

            if (result.success) {
                TempData["SuccessMessage"] = "Membership created Sucessfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.error;
            await PopulateDropDownAsync (ct);
            return View(model);
        }


        // Delete
        [HttpPost]
        public async Task<IActionResult> Cancel(int id , CancellationToken ct)
        {
            var result = await _membershipService.DeleteMembershipAsync(id, ct);
            TempData[result.success ? " SuccessMessage" : "ErrorMessage"] = result.success? "Membership Cancelled" : result.error;
            return RedirectToAction(nameof(Index));
        }




    // Method to get drop down list
    private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetAllPlansFromDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetAllMembersFromDropDownAsync(ct), "Id", "Name");

        }

    }

}
