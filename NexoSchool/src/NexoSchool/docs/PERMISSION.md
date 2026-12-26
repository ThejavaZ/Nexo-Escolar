# Laranet Permissions

`install:permission` added `Laranet.Permission 0.4.12`, patched
`AppDbContext` to implement `IPermissionDbContext` with the three permission
`DbSet` properties and `modelBuilder.ApplyLaranetPermissions()`, and generated
`Config/PermissionConfig.cs`.

## Remaining steps

1. Add `builder.Services.AddPermissionConfiguration();` once in `Program.cs`.
2. Create the tables with `dotnet ef migrations add AddPermissions`
   (or re-run `laranet install:permission --migration`).
   Migrations are never applied automatically.

## Usage

```csharp
[Permission("students.view")]
[HttpGet]
public IActionResult Index() => ...

await permissions.CreatePermissionAsync("students.view");
await permissions.AssignToRoleAsync("Administrator", "students.view");
await permissions.AssignToUserAsync(userId, "students.delete");
await permissions.DenyToUserAsync(userId, "students.delete");
```

Effective precedence: direct user denial > direct user grant >
role grants > deny by default. Roles remain owned by Identity.

## Optional HTTP endpoints

`install:permission --endpoints` generated `Routes/PermissionEndpoints.cs`.
Add `app.MapPermissionEndpoints();` once in `Program.cs`. All routes require
authentication:

| Route | Purpose |
| --- | --- |
| `GET/POST /api/permissions`, `DELETE /api/permissions/{name}` | Permission catalog (managed through `IPermissionService`). |
| `GET/POST /api/roles`, `DELETE /api/roles/{name}` | Identity roles (managed through `RoleManager<IdentityRole>`). |
| `GET/POST/DELETE /api/roles/{roleName}/permissions[/{permissionName}]` | Role permission assignments. |
| `GET/POST/DELETE /api/users/{userId}/permissions[/{permissionName}]` | Direct grants, `.../deny` for explicit denials, and effective permissions. |
| `GET /api/audit/identity` | **Read-only** inspection of Identity and permission tables (tokens masked). |

Edit `Routes/PermissionEndpoints.cs` to add authorization policies such as
`RequireAuthorization("permissions.manage")` before exposing management routes.
