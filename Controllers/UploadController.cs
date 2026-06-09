using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PetShopProj.Models.DataAnnotations;
using System.IO;

namespace PetShopProj.Controllers
{
    public class UploadController : Controller
    {
        readonly ILogger<UploadController> _logger;
        readonly IWebHostEnvironment _env;

        public UploadController(ILogger<UploadController> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Please select a file to upload.");
                return View();
            }

            // Optional: validate binary signature
            if (!ValidateFileAttribute.IsFileValid(file))
            {
                ModelState.AddModelError(string.Empty, "The uploaded file content is not valid or is not a supported file type.");
                return View();
            }

            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);

            var uniqueName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploads, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation("File uploaded: {File}", uniqueName);

            return RedirectToAction("Success", new { fileName = uniqueName });
        }

        [HttpGet]
        public IActionResult Success(string fileName)
        {
            ViewBag.FileName = fileName;
            return View();
        }
    }
}
