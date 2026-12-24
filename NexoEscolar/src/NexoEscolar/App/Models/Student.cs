using System.ComponentModel.DataAnnotations;
using NexoEscolar.Common;
using Laranet.EntityFrameworkCore.Conventions;

namespace NexoEscolar.App.Models;

/// <summary>
/// Persisted object. The Laranet auditing and soft-delete conventions maintain the
/// timestamp and deletion flags when the entity implements their interfaces.
/// </summary>
public sealed class Student : Entity
{
    [MaxLength(100)]
    public string LastName { get; set; } = null!;
    [MaxLength(100)]
    public string? Email { get; set; } = null;
    public DateTimeOffset DateOfBirth { get; set; }
}
