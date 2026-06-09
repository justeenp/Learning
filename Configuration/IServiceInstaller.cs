namespace PetShopProj.Configuration
{
    /// <summary>
    /// Represents a contract for installing services into the application's dependency injection container.
    /// Useful for separating concerns and modularizing startup services configuration.
    /// </summary>
    public interface IServiceInstaller
    {
        /// <summary>
        /// Registers dependencies and configurations to the application's service collection container.
        /// </summary>
        /// <param name="services">The service collection to inject dependencies into.</param>
        /// <param name="configuration">The configuration object containing app settings.</param>
        /// <param name="environmentName">Name of the hosting environment.</param>
        void Install(IServiceCollection services, IConfiguration configuration, string environmentName = "");
    }
}