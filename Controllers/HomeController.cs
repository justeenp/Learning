using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using PetShopProj.Hubs;
using PetShopProj.Models;
using PetShopProj.Models.HelperModels.NonGeneric;
using PetShopProj.Repositories;
using PetShopProj.ViewModels;
using System.Data;
using System.Diagnostics;

namespace PetShopProj.Controllers
{
    /// <summary>
    /// Renders public catalog storefront pages and provides administrative features 
    /// for creating, editing, and deleting animals or categories.
    /// Handles in-memory caching, file uploads, and session tracking.
    /// </summary>
    public class HomeController : Controller
    {
        readonly ILogger _logger;
        readonly IRepository _repo;
        readonly IWebHostEnvironment _hostingEnvironment;
        readonly IMemoryCache _memoryCache;
        readonly IHubContext<CallCenterHub, ICallCenterHub> _hubContext;
        const string ANIMAL_KEY = "animale"; // MemoryCache prefix
        const string VISIT_COUNT_KEY = "Visit_Count"; // Session count key

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        public HomeController(IRepository repository,
            IWebHostEnvironment hostingEnvironment,
            ILogger<HomeController> logger,
            IMemoryCache memoryCache,
            IHubContext<CallCenterHub, ICallCenterHub> hubContext)
        {
            _logger = logger;
            _repo = repository;
            _memoryCache = memoryCache;
            _hubContext = hubContext;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Renders the Storefront home page showing the most popular animals, and increments the visitor count in the session.
        /// </summary>
        public IActionResult Index()
        {
            // Increment the visitor count stored in Session
            int? visitorCount = HttpContext.Session.GetInt32(VISIT_COUNT_KEY);
            if (visitorCount.HasValue)
                visitorCount++;
            else
                visitorCount = 1;

            HttpContext.Session.SetInt32(VISIT_COUNT_KEY, visitorCount.Value);
            _logger.LogInformation($"(session) Number of Home visits: {visitorCount}");

            return View(_repo.GetMostPopularAnimals(2));
        }

        /// <summary>
        /// Renders the privacy policy page.
        /// </summary>
        public IActionResult Privacy() => View();

        /// <summary>
        /// Renders a generic error details view.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        /// <summary>
        /// Action demonstrating AJAX functionality.
        /// </summary>
        public IActionResult AjaxRequest() => View();

        /// <summary>
        /// Renders animals belonging to a specific category, or all categories if specified.
        /// </summary>
        /// <param name="category">The name of the category to filter by (default is "All").</param>
        public IActionResult Categories(string category = "All")
        {
            // Create a dropdown list containing available categories + an "All" choice
            IEnumerable<SelectListItem> categoriesOptions = _repo.GetCategory()
                .Select(c => c.Name).Reverse().Append("All").Reverse().Select(c => new SelectListItem()
                {
                    Text = c,
                    Value = c,
                    Selected = c == category
                });
            return View(new CatalogTupleModel(categoriesOptions, _repo.GetCategory(category).ToList()));
        }

        /// <summary>
        /// Searches the database for animals containing the search text in their name.
        /// </summary>
        /// <param name="text">The search query text.</param>
        [HttpPost]
        public IActionResult Search(string text = "")
        {
            return View(new SearchTupleModel(_repo.SearchAnimals(text), text));
        }

        /// <summary>
        /// Retrieves and renders details of a specific animal. Utilizes IMemoryCache to cache retrieval results.
        /// </summary>
        /// <param name="id">The unique ID of the animal.</param>
        [HttpGet]
        public IActionResult Animal(int id)
        {
            if (id <= 0)
            {
                _logger.LogError($"{id} not valid id attempt");
                this.HttpContext.Response.StatusCode = 418; // I'm a teapot
                return StatusCode(StatusCodes.Status418ImATeapot);
            }

            Animal animal;
            var secretKeyById = $"{ANIMAL_KEY}{id}";

            // Look for the animal in cache first to prevent database hits
            if (!_memoryCache.TryGetValue<Animal>(secretKeyById, out animal))
            {
                animal = _repo.GetAnimal(id);
                MemoryCacheEntryOptions options = new();
                options.SetPriority(CacheItemPriority.Low);
                options.SetSlidingExpiration(new TimeSpan(1000000));
                _memoryCache.Set(secretKeyById, animal);
            }

            return View(animal);
        }

        /// <summary>
        /// Processes form submission adding a user comment to an animal.
        /// </summary>
        /// <param name="id">The unique ID of the animal.</param>
        /// <param name="comment">The text content of the comment.</param>
        [HttpPost]
        public IActionResult Animal(int id, string comment)
        {
            if (comment != null && comment != string.Empty)
            {
                _repo.AddComment(id, comment);
                _logger.LogInformation("!! Attempted to add an empty comment");
            }

            return View(_repo.GetAnimal(id));
        }

        /// <summary>
        /// Renders purchase transaction information page for a specific animal.
        /// </summary>
        public IActionResult BuyAnimal(int id) => View(_repo.GetAnimal(id));

        /// <summary>
        /// Renders the Add Animal view (Admin only).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddAnimal() => View(new AddAnimalViewModel { AllCategories = _repo.GetCategory() });

        /// <summary>
        /// Inserts a new animal record and saves its uploaded photo. (Admin only).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddAnimal(AddAnimalViewModel model)
        {
            if (ModelState.IsValid)
            {
                Animal newAnimal = new()
                {
                    Name = model.Name,
                    Age = model.Age,
                    Description = model.Description,
                    PicturePath = UploadImage(model), // Process file upload
                    Category = _repo.GetCategoryById(model.CategoryId)
                };

                _repo.AddAnimal(newAnimal);
                return RedirectToAction(nameof(Animal), new { id = newAnimal.Id });
            }

            _logger.LogError("!! Attempted to add an invalid image");
            return View("InvalidImageError", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        }

        /// <summary>
        /// Renders the edit animal details page (Admin only).
        /// </summary>
        /// <param name="id">The unique ID of the animal to edit.</param>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult EditAnimal(int id)
        {
            var animal = _repo.GetAnimal(id);
            EditAnimalViewModel editAnimalViewModel = new()
            {
                Id = animal!.Id,
                Name = animal.Name,
                Age = animal.Age,
                Description = animal.Description,
                CategoryId = animal.Category!.Id,
                ExistingPhotoPath = animal.PicturePath,
                AllCategories = _repo.GetCategory()
            };
            return View(editAnimalViewModel);
        }

        /// <summary>
        /// Updates animal details, replacing the old file path on the disk if a new image was uploaded (Admin only).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult EditAnimal(EditAnimalViewModel model)
        {
            if (ModelState.IsValid)
            {
                var animal = _repo.GetAnimal(model.Id);
                animal!.Name = model.Name;
                animal.Age = model.Age;
                animal.Description = model.Description;
                animal.Category = _repo.GetCategoryById(model.CategoryId);

                // If user uploaded a new image, delete old image file and save new one
                if (model.Picture != null)
                {
                    if (model.ExistingPhotoPath != null)
                    {
                        string filePath = Path.Combine(_hostingEnvironment.WebRootPath,
                            "images", "animalsImages", model.ExistingPhotoPath);
                        System.IO.File.Delete(filePath);
                    }
                    animal.PicturePath = UploadImage(model);
                }

                _repo.SaveChanges();
                return RedirectToAction(nameof(Animal), new { id = animal.Id });
            }

            _logger.LogError("!! Attempted to add an invalid image");
            return View("InvalidImageError", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        }

        /// <summary>
        /// Uploads the animal image file to local wwwroot and returns a unique file name.
        /// </summary>
        string? UploadImage(AddAnimalViewModel model)
        {
            string? uniqueFileName = null;
            if (ModelState.IsValid)
            {
                string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "images", "animalsImages");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.Picture.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                    model.Picture.CopyTo(fileStream);
            }

            return uniqueFileName;
        }

        /// <summary>
        /// Deletes the animal record and its photo file from disk (Admin only).
        /// </summary>
        /// <param name="id">The unique ID of the animal to delete.</param>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteAnimal(int id)
        {
            var animal = _repo.GetAnimal(id);
            if (animal != null && animal.PicturePath != null)
            {
                var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "images", "animalsImages", animal.PicturePath);
                System.IO.File.Delete(filePath);
            }
            _repo.DeleteAnimal(id);
            return RedirectToAction(nameof(Categories));
        }

        /// <summary>
        /// Renders category manager view listing all categories (Admin only).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ManageCategories() => View(_repo.GetCategory());

        /// <summary>
        /// Deletes a category if it has no associated animals (Admin only).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult ManageCategories(int id)
        {
            var category = _repo.GetCategoryById(id)!;

            // Enforce constraint that category must be empty of animals before deleting
            if (category.Animals!.Count != 0)
            {
                _logger.LogError("!! Attempted to remove category with animals.");
                return View("RemoveCategoryError");
            }

            _repo.DeleteCategory(id);
            return View(_repo.GetCategory());
        }

        /// <summary>
        /// Renders the Add Category form (Admin only).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCategory() => View();

        /// <summary>
        /// Saves a new category to the database (Admin only).
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCategory(AddCategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                var newCategory = new Category { Name = model.Name };

                _repo.AddCategory(newCategory);
                _logger.LogInformation("A category has been added.");
                return RedirectToAction(nameof(ManageCategories));
            }
            return View();
        }
    }
}