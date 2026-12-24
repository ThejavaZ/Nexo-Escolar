using System.ComponentModel.DataAnnotations;

namespace NexoEscolar.App.Http.Requests;

/// <summary>
/// STUB — replace with the payload your endpoint accepts. Fields come from --fields.
/// </summary>
public sealed record UpdateStudentRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;
}
