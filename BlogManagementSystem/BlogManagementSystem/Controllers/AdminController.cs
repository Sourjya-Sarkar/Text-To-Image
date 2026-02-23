using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BlogManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;

        public AdminController(IAdminService adminService, RoleManager<Role> roleManager, UserManager<User> userManager)
        {
            _adminService = adminService;
            _roleManager = roleManager;
            _userManager = userManager;
        }
        public IActionResult Index() => View();

        public async Task<IActionResult> ManageUsers(int page = 1)
        {
            if (page < 1) page = 1;
            int pageSize = 10;

            var currentUserId = _userManager.GetUserId(User);
            var (users, totalCount) = await _adminService.GetPagedUsersAsync(page, 10, currentUserId);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View(users);
        }

        #region CREATE USER
        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(RegisterRequestDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.CreateUserAsync(model);

            if (result.Succeeded)
            {
                TempData["success"] = "User created successfully!";
                return RedirectToAction(nameof(ManageUsers));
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
                else
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }
        #endregion

        #region EDIT USER
        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _adminService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var model = new EditUserDto
            {
                Id = user.Id,
                Username = user.UserName,
                Email = user.Email,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(EditUserDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.UpdateUserAsync(model);

            if (result.Succeeded)
            {
                TempData["success"] = "User edited successfully!";
                return RedirectToAction(nameof(ManageUsers));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
        #endregion

        #region DELETE USER
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _adminService.DeleteUserAsync(id, User.Identity.Name);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault()?.Description;
            }
            else
            {
                TempData["success"] = "User deleted successfully!";
            }
                return RedirectToAction(nameof(ManageUsers));
        }
        #endregion

    }
}