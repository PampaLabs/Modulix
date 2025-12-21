namespace Modulix;

/// <summary>
/// Provides extension methods for <see cref="IServiceBindingCollection"/>.
/// </summary>
public static class ServiceBindingCollectionExtensions
{
    /// <summary>
    /// Adds a service binding for the specified service type to the collection.
    /// </summary>
    /// <param name="bindings">The collection of service bindings.</param>
    /// <param name="serviceType">The type of the service to bind.</param>
    /// <returns>The updated collection of service bindings.</returns>
    public static IServiceBindingCollection AddBinding(this IServiceBindingCollection bindings, Type serviceType)
    {
        var binding = new ServiceBinding(serviceType);
        bindings.Add(binding);
        return bindings;
    }

    /// <summary>
    /// Adds a service binding for the specified service type to the collection.
    /// </summary>
    /// <typeparam name="TService">The type of the service to bind.</typeparam>
    /// <param name="bindings">The collection of service bindings.</param>
    /// <returns>The updated collection of service bindings.</returns>
    public static IServiceBindingCollection AddBinding<TService>(this IServiceBindingCollection bindings)
        where TService : class
    {
        return AddBinding(bindings, typeof(TService));
    }
}
