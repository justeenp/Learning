using Microsoft.AspNetCore.Identity;
using PetShopProj.Data;

namespace PetShopProj.Configuration
{
    /// <summary>
    /// Service installer for registering authentication, authorization, ASP.NET Identity, and cross-origin settings.
    /// Implements <see cref="IServiceInstaller"/>.
    /// </summary>
    public class AuthenticationAndAuthorizationServiceInstaller : IServiceInstaller
    {
        /// <summary>
        /// Registers authentication-related services, session middleware dependencies, and password policies.
        /// </summary>
        /// <param name="services">The service collection to inject dependencies into.</param>
        /// <param name="configuration">The application configuration object.</param>
        /// <param name="environmentName">Name of the hosting environment.</param>
        public void Install(IServiceCollection services, IConfiguration configuration, string environmentName)
        {
            // Register Cross-Origin Resource Sharing (CORS) services.
            services.AddCors();

            // Register session state services.
            services.AddSession();

            // Register SignalR services, enabling detailed errors for debugging.
            services.AddSignalR(cfg => cfg.EnableDetailedErrors = true);

            // Configure ASP.NET Core Identity with relaxed password strength requirements for demo purposes.
            services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.Password.RequiredUniqueChars = 0;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireDigit = false;
            }).AddEntityFrameworkStores<PetDbContext>();

            // Configure password hashing compatibility for ASP.NET Identity version 2.
            services.Configure<PasswordHasherOptions>(options => options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV2);

            // Configure cookie policies, enforcing user consent and cross-site cookie behavior.
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            // Set the login path for application cookies redirecting unauthorized requests.
            services.ConfigureApplicationCookie(cfg => cfg.LoginPath = "/Login");
        }
    }
}
