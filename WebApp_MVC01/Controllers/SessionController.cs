using GymManagment.BLL.Services.Classes;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using System.Threading.Tasks;

namespace WebApp_MVC01.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        
        // Get : baseURL/Session/index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions.value); // WATCH OUT
        }

        // Create

        [HttpGet]
        public async Task<IActionResult> Create() {
           await DropDownList();
            return View(); }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            // Check model state
            if (!ModelState.IsValid)
            {
               await DropDownList();
                return View(model);
            }
            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (result.success) { 
            
                TempData["SuccessMessage"] = "Session Created";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = " Failed To Create Session";
            await DropDownList();
            return View(model);
        }


        // Get Details
        // GET :: BaseUrl/Session/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var result = await _sessionService.GetSessionByIdAsync(id, ct);
            if (result.success) 
                return View(result.value);
            else
            {
                TempData["Error Message"] = result.error;
                return RedirectToAction(nameof (Index));
            }
        }

        // Update
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionToUpdate(id, ct);
            if (result.success)
            {
                await GetTrainerList();

                return View(result.value);
            }
            else
            {
                TempData["Error Message"] = result.error;
                return RedirectToAction(nameof(Index));
            }

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdateSessionViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await GetTrainerList();
                return View(model);
            }
            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if(result.success)
            {
                TempData["SuccessMessage"] = " Session Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return View(model); 
            }
        }

        // Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionByIdAsync(id, ct);

            if (session == null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);

            if (result.success)
                TempData["SuccessMessage"] = "Session Deleted Sucessfully";
            else
                TempData["ErrorMessage"] = "Can't Delete the Session";

            return RedirectToAction(nameof(Index));
        }
        private async Task GetTrainerList()
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerFromDropDown(), "Id", "Name");

        }
        private async Task DropDownList()
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerFromDropDown(), "Id", "Name");
            ViewBag.Categories = new SelectList(await _sessionService.GetCategoryFromDropDown(), "Id", "CategoryName");

        }
    }
}
