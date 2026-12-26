using Laranet.EntityFrameworkCore.Extensions;
using NexoSchool.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Laranet.Permission;
using Laranet.Permission.Entities;

namespace NexoSchool.DbContexts;

/// <summary>
/// The application database context. Identity owns the user, role, and token tables;
/// entity-specific configuration lives in <c>Database/Configurations</c> and is applied
/// by <see cref="ModelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly)"/>.
/// </summary>
public sealed partial class AppDbContext : IdentityDbContext<User, IdentityRole, string>, IPermissionDbContext
{
    public DbSet<Laranet.Permission.Entities.Permission> Permissions => Set<Laranet.Permission.Entities.Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyLaranetPermissions();

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Hides soft-deleted rows from every query. AddLaranetSoftDelete only converts
        // Remove into an UPDATE; without this filter the deleted row is still returned
        // by reads.
        modelBuilder.ApplySoftDeleteQueryFilters();
    }
}
