using GymManagment.BLL.Services.Classes;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Trainer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp_MVC01.Controllers
{
    //[Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        // Get all trainers
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await  _trainerService.GetAllAsync(ct:ct);
            return View(trainers.value);
        }

        // Show Trainer Form
        [HttpGet]
        public IActionResult Create() => View();

        // Create trainer
        [HttpPost]
        public async Task<IActionResult> CreateTrainer (CreateTrainerViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);

            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (result.success)
            {
                TempData["SuccessMessage"] = "Trainer Created Sucessfully";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "A trainer with the same email or phone already exists.");
            return View(nameof(Create), model);
        }

        // Get Trainer Details
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);

            if (!result.success)
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

            return View(result.value);
        }


        // Get Trainer to Edit
        public async Task<IActionResult> GetTrainerToUpdate(int id, CancellationToken ct)
        {
            var result = await _trainerService.GetTrainerToUpdateAsync(id, ct);

            if (!result.success)
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

            return View(result.value);
        }


        // Update Trainers
        public async Task<IActionResult> UpdateTrainer([FromRoute] int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Trainer Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.error ?? "Trainer Failed to be Updated";
            return View(model);
        }


        // Show Delete Message

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);

            if (result.success)
                TempData["SuccessMessage"] = "Trainer Deleted Sucessfully";
            else
                TempData["ErrorMessage"] = "Can't Delete the Trainer";

            return RedirectToAction(nameof(Index));
        }

    }
}

