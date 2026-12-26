using Nexo.App.Models;

namespace Nexo.App.Http.Contracts;

public sealed record StudentResource
{
    public string Name { get; init; } = string.Empty;
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public bool Status { get; init; }

    public static StudentResource FromEntity(Student entity)
    {
        return new StudentResource
        {
            Name = entity.Name!,
            LastName = entity.LastName,
            Email = entity.Email,
            Status = entity.Status
        };
    }
}
