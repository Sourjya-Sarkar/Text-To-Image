using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly IRegisterService _registerService;
        private readonly SignInManager<User> _signInManager;

        public AuthController(IRegisterService registerService, SignInManager<User> signInManager)
        {
            _registerService = registerService;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequestDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var result = await _registerService.RegisterUserAsync(model);
                if (result.Succeeded)
                {
                    return RedirectToAction("Dashboard", "Auth");
                }


            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    isPersistent: false,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Dashboard", "Auth");
                }
            }
            catch { ModelState.AddModelError(string.Empty, "Invalid login attempt."); }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

    }
}