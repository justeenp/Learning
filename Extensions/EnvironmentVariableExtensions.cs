namespace PetShopProj.Extensions
{
    /// <summary>
    /// Extension helper methods for managing environment variables and application configurations.
    /// </summary>
    public static class EnvironmentVariableExtensions
    {
        /// <summary>
        /// Retrieves the appropriate database connection string dynamically depending on the current hosting environment name.
        /// </summary>
        /// <param name="configuration">The application configuration object.</param>
        /// <param name="environmentName">Name of the hosting environment (e.g. Development, Production).</param>
        /// <returns>The corresponding connection string.</returns>
        public static string GetConnectionStringFromEnvironment(this IConfiguration configuration, string environmentName = "") =>
            string.IsNullOrEmpty(environmentName) ?
                configuration[$"ConnectionStrings:DefaultConnection"] :
                configuration[$"ConnectionStrings:{environmentName}"];
    }
}
