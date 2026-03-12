using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Text_To_Image.Interface;
using Text_To_Image.Models;

namespace Text_To_Image.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGeneratedImageService _imageService;

        public HomeController(IGeneratedImageService imageService)
        {
            _imageService = imageService;
        }

        #region Using TempData
        //[HttpGet]
        //public IActionResult Index()
        //{
        //    string modelJson = string.Empty;

        //    if (TempData["SavedModel"] != null)
        //        modelJson = TempData["SavedModel"] as string;

        //    if (!string.IsNullOrEmpty(modelJson))
        //    {
        //        var model = JsonSerializer.Deserialize<ImageViewModel>(modelJson);

        //        model.GeneratedImage = TempData["GeneratedImage"] as string;

        //        return View(model);
        //    }

        //    return View(new ImageViewModel());
        //}

        //[HttpPost]
        //public IActionResult Index(ImageViewModel model)
        //{
        //    if (ModelState.IsValid && !string.IsNullOrEmpty(model.Text))
        //    {
        //        var image = _imageService.GeneratedImage(model);
        //        TempData["GeneratedImage"] = image;
        //        TempData["SavedModel"] = JsonSerializer.Serialize(model);

        //        return RedirectToAction(nameof(Index));
        //    }

        //    return View(model);
        //}
        #endregion

        //[HttpGet]
        //public IActionResult Index()
        //{

        //    return View(new ImageViewModel());
        //}

        //[HttpPost]
        //public IActionResult Index(ImageViewModel model)
        //{
        //    if (ModelState.IsValid && !string.IsNullOrEmpty(model.Text))
        //    {
        //        model.GeneratedImage = _imageService.GeneratedImage(model);
        //        return View(model);

        //    }
        //    return RedirectToAction(nameof(Index));

        //}

        #region Using Session
        [HttpGet]
        public IActionResult Index()
        {

            string modelJson = HttpContext.Session.GetString("ModelState");

            if (!string.IsNullOrEmpty(modelJson))
            {
                var model = JsonSerializer.Deserialize<ImageViewModel>(modelJson);
                HttpContext.Session.Remove("ModelState");
                return View(model);
            }
            return View(new ImageViewModel());

        }

        [HttpPost]
        public IActionResult Index(ImageViewModel model)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(model.Text))
            {
                model.GeneratedImage = _imageService.GeneratedImage(model);
                string modelJson = JsonSerializer.Serialize(model);

                HttpContext.Session.SetString("ModelState", modelJson);

                return RedirectToAction(nameof(Index));
            }

            return View(new ImageViewModel());
        }
        #endregion
    }
}