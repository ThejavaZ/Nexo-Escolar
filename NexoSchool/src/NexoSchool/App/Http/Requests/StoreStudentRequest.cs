using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Nexo.App.Http.Requests;

/// <summary>
/// STUB — replace with the payload your endpoint accepts. Fields come from --fields.
/// </summary>
public sealed record StoreStudentRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;
    [Required]
    [StringLength(100)]
    public string LastName { get; init; } = null!;

    [Required]
    [StringLength(255)]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "El formato del correo debe ser texto@texto.texto")]
    public string? Email { get; set; }
}
