using Blog_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IContentService _contentService;
        public HomeController(IContentService contentService)
        {
            _contentService = contentService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationtoken)
        {
            var blogs = await _contentService.GetContentAsync(cancellationtoken);
            return View(blogs);
        }
    }
}
