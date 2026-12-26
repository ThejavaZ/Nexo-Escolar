using NexoSchool.DbContexts;

namespace NexoSchool.Config;

/// <summary>
/// Registers Laranet permissions for <see cref="AppDbContext"/>.
/// Call <c>builder.Services.AddPermissionConfiguration();</c> once in Program.cs.
/// </summary>
public static class PermissionConfig
{
    /// <summary>
    /// Adds the permission store, service, cache, and authorization integration.
    /// </summary>
    public static IServiceCollection AddPermissionConfiguration(
        this IServiceCollection services)
    {
        services.AddLaranetPermissions<AppDbContext>();

        return services;
    }
}