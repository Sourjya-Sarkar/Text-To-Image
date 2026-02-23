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

        [Authorize]
        public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationtoken = default)
        {
            int pageSize = 5;
            var (items, totalCount) = await _contentService.GetPagedContentAsync(page, pageSize, cancellationtoken);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            return View(items);
        }

        [Authorize]
        public async Task<IActionResult> Details(Guid Id, CancellationToken cancellationToken)
        {
            var content = await _contentService.GetContentDetailsAsync(Id, cancellationToken);

            if (content == null)
            {
                TempData["ErrorMessage"] = "The requested article was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(content);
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
                TempData["success"] = "Blog post published successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(content);
        }

        [HttpGet("Blog/Edit/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit([FromRoute] Guid id, CancellationToken cancellationtoken)
        {

            var content = await _contentService.GetContentDetailsAsync(id, cancellationtoken);

            if (content == null)
            {
                TempData["ErrorMessage"] = "The requested article was not found.";
                return RedirectToAction(nameof(Index));
            }


            return View(content);
        }


        [HttpPost("Blog/Edit/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid id, Content content, CancellationToken cancellationtoken)
        {
            if (id != content.Id)
            {
                return BadRequest("ID mismatch");
            }

            ModelState.Remove("Author");
            ModelState.Remove("AuthorId");

            if (ModelState.IsValid)
            {
                await _contentService.UpdateContentAsync(content, cancellationtoken);
                return RedirectToAction(nameof(Index));
            }

            return View(content);
        }

        [HttpPost("Blog/Delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirm(Guid id, CancellationToken cancellationtoken)
        {
            var content = await _contentService.GetContentDetailsAsync(id, cancellationtoken);

            var currentUserId = _userManager.GetUserId(User);
            if (content.AuthorId.ToString() != currentUserId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            await _contentService.DeleteContentAsync(id, cancellationtoken);
            return RedirectToAction(nameof(Index));
        }
    }
}

