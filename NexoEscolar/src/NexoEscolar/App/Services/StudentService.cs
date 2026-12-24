using NexoEscolar.App.Http.Repository;
using NexoEscolar.App.Models;
using NexoEscolar.Services.Interfaces;

namespace NexoEscolar.App.Services;

public sealed class StudentService(IStudentRepository repository) : IStudentService
{
    public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => null!;

    public async Task<Student> CreateAsync() => null!;
    public async Task<Student?> UpdateAsync() => null!;
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await repository.GetByIdAsync(id, cancellationToken);

        if (student is null) return false;

        await repository.DeleteAsync(student, cancellationToken);
        return true;
    }
}
