using BlogManagementSystem.Interfaces;
using BlogManagementSystem.Models;
using BlogManagementSystem.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    // [Route("Blog")]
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
        // [Route("Index")]
        public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationtoken = default)
        {
            int pageSize = 5;
            var (items, totalCount, actualPage) = await _contentService.GetPagedContentAsync(page, pageSize, cancellationtoken);
            if (page != actualPage)
            {
                return RedirectToAction(nameof(Index), new { page = actualPage });
            }
            ViewBag.CurrentPage = actualPage;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            return View(items);
        }

        [Authorize]
        //[Route("Details")]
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
        public async Task<IActionResult> Create(ContentViewModel contentViewModel, CancellationToken cancellationtoken)
        {
            if (!ModelState.IsValid)
            {
                return View(contentViewModel);
            }
            var userId = _userManager.GetUserId(User);
            if (Guid.TryParse(userId, out Guid currentUserId))
            {
                await _contentService.CreateContentAsync(contentViewModel, currentUserId, cancellationtoken);
                TempData["success"] = "Blog post published successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(contentViewModel);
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
        public async Task<IActionResult> Edit(Guid id, ContentViewModel contentViewModel, CancellationToken cancellationtoken)
        {
            if (id != contentViewModel.Id)
            {
                return BadRequest("ID mismatch");
            }
            if (ModelState.IsValid)
            {
                await _contentService.UpdateContentAsync(contentViewModel, cancellationtoken);
                return RedirectToAction(nameof(Index));
            }
            return View(contentViewModel);
        }

        [HttpPost("Blog/Delete/{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteConfirm(Guid id, CancellationToken cancellationtoken)
        {
            var content = await _contentService.GetContentDetailsAsync(id, cancellationtoken);
            var currentUserId = _userManager.GetUserId(User);
            await _contentService.DeleteContentAsync(id, cancellationtoken);
            return RedirectToAction(nameof(Index));
        }
    }
}

