using NexoEscolar.App.Models;

namespace NexoEscolar.Services.Interfaces;

public interface IStudentService
{
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Student>> ListAsync(CancellationToken cancellationToken = default);
    Task<Student> CreateAsync(CancellationToken cancellationToken = default);
    Task<Student?> UpdateAsync(CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}