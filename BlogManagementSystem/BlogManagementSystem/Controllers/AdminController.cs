using BlogManagementSystem.DTO;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }
        public IActionResult Index() => View();

        public async Task<IActionResult> ManageUsers(int page = 1)
        {
            if (page < 1) page = 1;
            int pageSize = 3;

            var (users, totalCount) = await _adminService.GetPagedUsersAsync(page, pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View(users);
        }

        #region DELETE USER
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _adminService.DeleteUserAsync(id, User.Identity.Name);

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault()?.Description;
            }

            return RedirectToAction(nameof(ManageUsers));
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
                return RedirectToAction(nameof(ManageUsers));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
        #endregion

        #region CREATE USER
        [HttpGet]
        public IActionResult CreateUser() => View();

        [HttpPost]
        public async Task<IActionResult> CreateUser(RegisterRequestDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.CreateUserAsync(model);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(ManageUsers));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
        #endregion

    }
}