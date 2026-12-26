using Laranet.Data.Pagination;
using Microsoft.Identity.Client.NativeInterop;
using Nexo.App.Http.Repository;
using Nexo.App.Models;
using Nexo.App.Services.Interfaces;
using Nexo.Common;

namespace Nexo.App.Services;

public sealed class StudentService(
    IStudentRepository repository) : IStudentService
{
    public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<PagedResult<Student>> ListAsync(PagedQuery query, CancellationToken cancellationToken = default) =>
        repository.ListAsync(query, cancellationToken);

    public async Task<Student> CreateAsync(
        string name,
        string lastName,
        string email,
        CancellationToken cancellationToken = default)
    {
        var normalisedName = name.Trim().ToUpper();
        var normalisedLastName = name.Trim().ToUpper();
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var student = new Student
        {
            Name = name.ToUpper().Trim(),
            LastName = normalisedLastName,
            Email = normalizedEmail
        };

        return await repository.CreateAsync(student, cancellationToken);
    }

    public async Task<Student> UpdateAsync(
        int id,
        string name,
        string lastName,
        string email,
        bool status,
        CancellationToken cancellationToken = default
    )
    {
        var student = await repository.GetByIdAsync(id, cancellationToken);

        student?.Name = name.Trim();
        student?.LastName = lastName.Trim();
        student?.Email = email.Trim().ToLowerInvariant();
        student?.Status = status;

        return await repository.UpdateAsync(student!, cancellationToken);

    }
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await repository.GetByIdAsync(id, cancellationToken);

        if (student is null) return false;

        return true;
    }
}
