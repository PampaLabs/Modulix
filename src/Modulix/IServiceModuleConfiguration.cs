namespace Modulix;

/// <summary>
/// Defines a contract for configuring a service module.
/// </summary>
public interface IServiceModuleConfiguration
{
    /// <summary>
    /// Configures the service module.
    /// </summary>
    /// <param name="options">The services module options.</param>
    void Configure(ServiceModuleOptionsBuilder options);
}
