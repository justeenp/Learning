using Microsoft.EntityFrameworkCore;
using PetShopProj.Data;
using PetShopProj.Extensions;
using PetShopProj.Repositories;

namespace PetShopProj.Configuration
{
    /// <summary>
    /// Service installer for registering core infrastructure services including repositories, 
    /// EF Core database context, and MVC controller options.
    /// Implements <see cref="IServiceInstaller"/>.
    /// </summary>
    public class InfrastuctureServiceInstaller : IServiceInstaller
    {
        /// <summary>
        /// Registers transient repository mappings, retrieves DB connection strings, and binds DB context with SQL Server.
        /// </summary>
        /// <param name="services">The service collection to inject dependencies into.</param>
        /// <param name="configuration">The application configuration object.</param>
        /// <param name="environmentName">Name of the hosting environment.</param>
        public void Install(IServiceCollection services, IConfiguration configuration, string environmentName)
        {
            // Bind interface IRepository to PetRepository for data access
            services.AddTransient<IRepository, PetRepository>();

            // Retrieve SQL database connection string based on the environment name
            string connectionString = configuration.GetConnectionStringFromEnvironment(environmentName);

            // Register Developer Page Exception Filter for EF Core DB migrations/migrations diagnostics
            services.AddDatabaseDeveloperPageExceptionFilter();

            // Configure MVC controllers and views, disabling camel-case JSON property naming policy
            services.AddControllersWithViews().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

            // Register DbContext using Lazy Loading Proxies and SQL Server provider
            services.AddDbContext<ICallCenterContext, PetDbContext>(options => 
                options.UseLazyLoadingProxies().UseSqlServer(connectionString));
        }
    }
}
