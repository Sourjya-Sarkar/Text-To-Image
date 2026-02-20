using Blog_Management_System.Services.Interfaces;
using BlogManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    public class BlogController : Controller
    {
        private readonly IContentService _contentService;
        private UserManager<User> _userManager;
        public BlogController(IContentService contentService, UserManager<User> userManager)
        {
            _contentService = contentService;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken cancellationtoken)
        {
            var blogs = await _contentService.GetContentAsync(cancellationtoken);
            return View(blogs);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Content content, CancellationToken cancellationtoken)
        {
            ModelState.Remove("Author");
            ModelState.Remove("AuthorId");
            if (!ModelState.IsValid)
            {
                return View(content);
            }

            var userId = _userManager.GetUserId(User);
            if (Guid.TryParse(userId, out Guid currentUserId))
            {

                await _contentService.CreateContentAsync(content, currentUserId, cancellationtoken);
                return RedirectToAction(nameof(Index));
            }

            return View(content);
        }
    }
}

