using BlogManagementSystem.DTO;
using BlogManagementSystem.Interfaces;
using BlogManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    //  [Route("Auth")]
    public class AuthController : Controller
    {
        private readonly IRegisterService _registerService;
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        public AuthController(IRegisterService registerService, SignInManager<User> signInManager, UserManager<User> userManager)
        {
            _registerService = registerService;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Dashboard", "Auth");
            }
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Dashboard", "Auth");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequestDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _registerService.RegisterUserAsync(model);

            if (result.Succeeded)
            {
                TempData["success"] = "Please check your email.";
                return View("RegisterConfirmation", model.Email);
            }

            foreach (var error in result.Errors)
            {
                if (error.Code == "DuplicatePhoneNumber")
                {
                    ModelState.AddModelError("PhoneNumber", error.Description);
                }
                else if (error.Code == "DuplicateEmail")
                {
                    ModelState.AddModelError("Email", error.Description);
                }
                else if (error.Code.Contains("Password"))
                {
                    ModelState.AddModelError("Password", error.Description);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    model.Password,
                    isPersistent: false,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    TempData["success"] = "Logged in Successfully!";
                    return RedirectToAction("Dashboard", "Auth");
                }

                if (result.IsNotAllowed)
                {
                    ModelState.AddModelError(string.Empty, "You must confirm your email before logging in.");
                    return View(model);
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["success"] = "You have been logged out successfully.";
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        [Authorize]
        //    [Route("Dashboard")]
        public IActionResult Dashboard()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Auth");
            }
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null) return RedirectToAction("Login", "Auth");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("Unable to load user");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["success"] = "Email confirmed! Welcome to your dashboard.";
                return RedirectToAction("Dashboard", "Auth");
            }
            TempData["error"] = "Email confirmation failed. The link may have expired.";
            return RedirectToAction("Login", "Auth");
        }

    }
}