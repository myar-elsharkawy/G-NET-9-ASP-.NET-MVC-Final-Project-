using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using System.Threading.Tasks;

namespace WebApp_MVC01.Controllers
{
  //  [Authorize(Roles = "SuperAdmin")] // Specify for each controller

    // Controller needed to be refactored to Result Pattern
    public class MemberController : Controller
    {
        // Member service
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        #region Get Members
        // GET : baseUrl/Member/Index => List all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            // service -> get all members
            var members = await _memberService.GetAllAsync(ct);
            return View(members);
        }

        // GET : baseUrl/Members/Details/{id} => Show details of a specific member
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
            }
            return View(member);
        }


        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var result = await _memberService.GetMemberHealthRecord(id, ct);

            if (!result.success)
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

            return View(result.value);
        }
        #endregion


        #region Create
        //GET : baseUrl/Members/Create => Show form to create a new member
        [HttpGet]
        public IActionResult Create() => View();

        
        // POST : baseUrl/Members/Create/{id} => Handle form submission to create a new member
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (result.success)
                TempData["SuccessMessage"] = "Member Created Sucessfully";
            else
                TempData["ErrorMessage"] = "Member Failed to be Created";

            return RedirectToAction(nameof(Index));

        }
        #endregion
        
        #region Edit
        // GET : baseUrl/Members/Edit/{id} => edit an existing member
        [HttpGet]
        public async Task<IActionResult> GetMemberToUpdate(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        // POST : baseUrl/Members/Edit/{id} => Handle form submission to update an existing member
        [HttpPost]
        public async Task<IActionResult> UpdateMember([FromRoute] int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (result.success)
                TempData["SuccessMessage"] = "Member Updated Sucessfully";
            else
                TempData["ErrorMessage"] = "Member Failed to be Updated";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete
        // GET : BaseUrl/Members/Delete/{id} => show validation page
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);

            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);

            if (result.success)
                TempData["SuccessMessage"] = "Member Deleted Sucessfully";
            else
                TempData["ErrorMessage"] = "Can't Delete the Member";

            return RedirectToAction(nameof(Index));
        }
        #endregion
        //[HttpGet]

        //public async Task<IActionResult> Picture(int id)
        //{
        //    var member = await _memberService.GetMemberDetailsByIdAsync(id);
        //    if (member == null) return NotFound(); 

        //    var result = _attachmentService.GetFile(member.Photo , "MembersPhoto")
        //    if (result == null ) return NotFound();
        //    return File(result.Value.stream, result.Value.contentType);

        //}


    }
    
}
