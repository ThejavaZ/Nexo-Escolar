using NexoEscolar.App.Models;

namespace NexoEscolar.App.Http.Repository;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Student>> ListAsync(CancellationToken cancellationToken = default);

    Task DeleteAsync(Student student, CancellationToken cancellationToken = default);
}