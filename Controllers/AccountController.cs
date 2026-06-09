using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PetShopProj.ViewModels;

namespace PetShopProj.Controllers
{
    /// <summary>
    /// Handles authentication requests, registration, and administration of user accounts.
    /// </summary>
    public class AccountController : Controller
    {
        readonly UserManager<IdentityUser> _userManager;
        readonly SignInManager<IdentityUser> _signInManager;
        readonly RoleManager<IdentityRole> _roleManager;
        readonly ILogger<HomeController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class with ASP.NET Identity services.
        /// </summary>
        public AccountController(UserManager<IdentityUser> userManager, 
            SignInManager<IdentityUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<HomeController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        /// <summary>
        /// Logs out the currently authenticated user and redirects to the home page.
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation($"An account has logged out !!");
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Renders the Login view.
        /// </summary>
        [HttpGet]
        public IActionResult Login() => View();
        
        /// <summary>
        /// Processes a login request using credentials submitted in the <see cref="LoginViewModel"/>.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Attempt sign-in with password, enabling session persistence if selected
                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"{model.UserName} has logged in !!");
                    return RedirectToAction("Index", "Home");
                }

                _logger.LogInformation($"!! Invalid Login Attempt username: {model.UserName}, pass:{model.Password}");
                ModelState.AddModelError(string.Empty, "Invalid Login Attempt");
            }
            return View(model);
        }

        /// <summary>
        /// Renders the Register view.
        /// </summary>
        [HttpGet]
        public IActionResult Register() => View();
        
        /// <summary>
        /// Registers a new user account and automatically logs them in upon success.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.UserName };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Log in the user immediately with non-persistent cookie session
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation($"New registration - username: {model.UserName}, pass: {model.Password}");
                    return RedirectToAction("Index", "Home");
                }

                // Add identity errors to model state to render in the validation summary
                foreach (var error in result.Errors)
                {
                    _logger.LogError("!!" + error.Description);
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        /// <summary>
        /// Admin endpoint showing all users in the system and indicating who has the "Admin" role.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageUsers()
        {
            var role = await _roleManager.FindByNameAsync("Admin");
            var model = new List<ManageUsersViewModel>();

            // Retrieve all users excluding the currently logged-in admin user
            foreach (var user in _userManager.Users.Where(u => u.UserName != User.Identity!.Name).ToList())
            {
                var userRoleViewModel = new ManageUsersViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName
                };

                // Check if user is associated with the Admin role
                if (await _userManager.IsInRoleAsync(user, role.Name))
                    userRoleViewModel.IsSelected = true;
                else
                    userRoleViewModel.IsSelected = false;
                
                model.Add(userRoleViewModel);
            }

            return View(model);
        }

        /// <summary>
        /// Processes batch role updates for users, adding or removing them from the "Admin" role.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageUsers(List<ManageUsersViewModel> model)
        {
            var role = await _roleManager.FindByNameAsync("Admin");

            foreach (var item in model)
            {
                var user = await _userManager.FindByIdAsync(item.UserId);

                // Add to role if selected and not currently in the role
                if (item.IsSelected && !await _userManager.IsInRoleAsync(user, role.Name))
                    await _userManager.AddToRoleAsync(user, role.Name);
                // Remove from role if unselected and currently in the role
                else if (!item.IsSelected && await _userManager.IsInRoleAsync(user, role.Name))
                    await _userManager.RemoveFromRoleAsync(user, role.Name);
            }

            return View(model);
        }
    }
}