using System.ComponentModel.DataAnnotations;
using Nexo.Common;
using Laranet.EntityFrameworkCore.Conventions;

namespace Nexo.App.Models;

/// <summary>
/// Persisted object. The Laranet auditing and soft-delete conventions maintain the
/// timestamp and deletion flags when the entity implements their interfaces.
/// </summary>
public sealed class Student : Entity
{
    public string LastName { get; set; } = null!;
    public string? Email { get; set; } = null!;
    public DateTimeOffset DateOfBirth { get; set; }
}
