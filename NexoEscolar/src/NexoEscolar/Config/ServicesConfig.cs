using NexoEscolar.App.Http.Repository;
using NexoEscolar.Database.Seeders;
using NexoEscolar.Services;
using NexoEscolar.Services.Interfaces;

namespace NexoEscolar.Config;

/// <summary>
/// Registers the application services and their collaborators.
/// </summary>
public static class ServicesConfig
{
    /// <summary>
    /// Registers application services. One line per service, so the place to look when
    /// wondering "where is this registered?" is always this file.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Scoped, not Singleton: the repository consumes AppDbContext, which is scoped
        // per request. A singleton would outlive it and hold a disposed context.
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<AdminSeeder>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<JwtTokenService>();

        return services;
    }
}
