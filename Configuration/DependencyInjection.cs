using System.Reflection;

namespace PetShopProj.Configuration
{
    /// <summary>
    /// Extension helper class to dynamically register dependencies on application startup.
    /// Scans provided assemblies for implementations of <see cref="IServiceInstaller"/> and invokes their installation methods.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Scans the specified assemblies for non-abstract classes implementing <see cref="IServiceInstaller"/>, 
        /// instantiates them, and runs their Install methods to register services.
        /// </summary>
        /// <param name="services">The service collection to inject dependencies into.</param>
        /// <param name="configuration">The configuration object containing settings.</param>
        /// <param name="assemblies">The assemblies to search for installers.</param>
        /// <returns>The modified service collection for method chaining.</returns>
        public static IServiceCollection InstallerServices(
            this IServiceCollection services,
            IConfiguration configuration,
            params Assembly[] assemblies)
        {
            // Scan assemblies, filter types that implement IServiceInstaller and are neither interface nor abstract, and instantiate them.
            IEnumerable<IServiceInstaller> serviceInstallers = assemblies
                .SelectMany(a => a.DefinedTypes)
                .Where(IsAssignableToType<IServiceInstaller>)
                .Select(Activator.CreateInstance)
                .Cast<IServiceInstaller>();

            // Run Install on each discovered installer class
            foreach (var serviceInstaller in serviceInstallers)
                serviceInstaller.Install(services, configuration, "");

            return services;

            // Local helper function checks if a type info implements type T, and is not abstract or an interface.
            static bool IsAssignableToType<T>(TypeInfo typeInfo) => 
                typeof(T).IsAssignableFrom(typeInfo) &&
                !typeInfo.IsInterface &&
                !typeInfo.IsAbstract;
        }
    }
}
