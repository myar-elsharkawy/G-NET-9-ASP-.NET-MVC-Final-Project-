using GymManagment.BLL.ViewModels.AccountViewModel;
using GymManagment.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebApp_MVC01.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
       // private readonly ILogger _logger;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager )//, ILogger logger)
        {
           _userManager = userManager;
            _signInManager = signInManager;
           // _logger = logger;
        }
        // Get : Login => empty form
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Post : signIn
        [HttpPost]
        public async Task<IActionResult> Login (LoginViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) {
                ModelState.AddModelError("InvalidLogin" , "Invalid Email or Password");
                return View(model);
            }

            // Sign In
            var result = await _signInManager.PasswordSignInAsync(user , model.Password , model.RememberMe , false);
            if (result.Succeeded) {
               // _logger.LogInformation($"User : {user.UserName} Logged In");
                return RedirectToAction(nameof(HomeController.Index), "Home"); // Home is Controller Name
            }
            else if (result.IsLockedOut)
            {
              //  _logger.LogWarning($"User {user.UserName} is locked out.");
                ModelState.AddModelError("InvalidLogin", "This Account locked out , Try Again");
                return View(model);
            }
            else
            {
                ModelState.AddModelError("Invalid Login", "Invalid Email or Password");
                return View(model);
            }
        }

        // Logout
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
