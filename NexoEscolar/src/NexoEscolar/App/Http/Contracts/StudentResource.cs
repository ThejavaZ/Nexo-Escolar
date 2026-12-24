using NexoEscolar.App.Models;

namespace NexoEscolar.App.Http.Contracts;

public sealed record StudentResource
{
    public string Name { get; init; } = string.Empty;

    public static StudentResource FromEntity(Student entity)
    {
        return new StudentResource
        {
        Name = entity.Name,
        };
    }
}
