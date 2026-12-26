namespace NexoSchool.Routes;

/// <summary>
/// Optional role, permission, and read-only Identity inspection endpoints.
/// Call <c>app.MapPermissionEndpoints();</c> once in Program.cs.
/// </summary>
public static class PermissionEndpoints
{
    /// <summary>
    /// Maps the Laranet permission endpoints (all require authentication).
    /// </summary>
    public static IEndpointRouteBuilder MapPermissionEndpoints(
        this IEndpointRouteBuilder endpoints) =>
        endpoints.MapLaranetPermissionEndpoints();
}