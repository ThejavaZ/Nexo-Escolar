using Laranet.AspNetCore.Extensions;
using Laranet.Data.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexo.App.Http.Contracts;
using Nexo.App.Http.Requests;
using Nexo.App.Services.Interfaces;
using Nexo.Common;

namespace Nexo.App.Http.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class StudentController(IStudentService students) : ControllerBase
{
    /// <summary>Lists resources.</summary>
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PagedQuery query,
    CancellationToken cancellationToken)
    {
        var result = await students.ListAsync(query, cancellationToken);

        var response = new PagedResult<StudentResource>(
            result.Items.Select(StudentResource.FromEntity).ToArray(),
            result.Page,
            result.PageSize,
            result.TotalCount
        );

        response.WritePaginationHeaders(Response);

        return Ok(response);
    }

    /// <summary>Returns one resource by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Show(int id, CancellationToken cancellationToken = default)
    {
        var student = await students.GetByIdAsync(id, cancellationToken);

        return student is null ? NotFound() : Ok(StudentResource.FromEntity(student));
    }

    /// <summary>Creates a resource.</summary>
    [HttpPost]
    public async Task<IActionResult> Store(
        [FromBody] StoreStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        var student = await students.CreateAsync(
            request.Name,
            request.LastName,
            request.Email!,
            cancellationToken
        );

        return CreatedAtAction(
            nameof(Show),
            new { id = student.Id },
            StudentResource.FromEntity(student)
        );
    }

    /// <summary>Updates a resource.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        var student = await students.UpdateAsync(
            id,
            request.Name,
            request.LastName,
            request.Email!,
            request.Status,
            cancellationToken
        );

        return student is null
        ? NotFound()
        : Ok(StudentResource.FromEntity(student));
    }

    /// <summary>Deletes a resource.</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Destroy(int id, CancellationToken cancellationToken)
    {
        return await students.DeleteAsync(id, cancellationToken)
        ? NoContent()
        : NotFound();
    }
}
