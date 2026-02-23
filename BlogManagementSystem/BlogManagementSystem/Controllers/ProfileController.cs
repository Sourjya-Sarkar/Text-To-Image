using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogManagementSystem.Services;

namespace BlogManagementSystem.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public ProfileController(IProfileService profileService, UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _profileService = profileService;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<IActionResult> Settings()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _profileService.GetProfileAsync(userId);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User);
            var result = await _profileService.ResetPasswordAsync(userId, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["Success"] = "Password updated successfully.";
                return RedirectToAction("Settings");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAccount()
        {
            var userId = _userManager.GetUserId(User);
            var result = await _profileService.DeleteAccountAsync(userId);

            if (result.Succeeded)
            {
                await _signInManager.SignOutAsync(); 
                return RedirectToAction("Login", "Auth");
            }
            return RedirectToAction(nameof(Settings));
        } 
    }
}
