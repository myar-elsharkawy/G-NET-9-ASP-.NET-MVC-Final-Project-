using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp_MVC01.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _bookingService.GetAllSessionsAsync(ct));

        // Create
        [HttpGet]
        public async Task<IActionResult> Create(int id, CancellationToken ct)
        {
            var members = await _bookingService.GetMemberFromDropDownAsync(id, ct);
            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.SessionId = id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken ct)
        {
            var result = await _bookingService.CreateNewBookingAsync(model, ct);
            TempData[result.success ? " SuccessMessage" : "ErrorMessage"] = result.success ? "Booking Created Successfully" : result.error;
            return RedirectToAction(nameof(GetMemberForUpcomingSession), new { id = model.SessionId });
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberForUpcomingSession(int id, CancellationToken ct)
        => View(await _bookingService.GetMembersForUpcomingBySessionIdAsync(id, ct));

        [HttpGet]
        public async Task<IActionResult> GetMemberForOngoingSession(int id, CancellationToken ct)
        => View(await _bookingService.GetMembersForOnGoingBySessionIdAsync(id, ct));

        [HttpPost]
        public async Task<IActionResult> Attended(int memberId, int sessionId, CancellationToken ct)
        {
            var result = await _bookingService.MarkAttendedAsync(memberId, sessionId, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"]
                = result.success ? "Attendance Recorded" : result.error;

            return RedirectToAction(nameof(GetMemberForOngoingSession), new { id = sessionId });

        }
    }
}
