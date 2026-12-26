using Laranet.Data.Pagination;
using Nexo.App.Models;
using Nexo.Common;

namespace Nexo.App.Http.Repository;

/// <summary>
/// Optional repository contract. Use it only when the abstraction is justified.
/// </summary>
public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResult<Student>> ListAsync(PagedQuery query, CancellationToken cancellationToken = default);
    Task<Student> CreateAsync(Student student, CancellationToken cancellationToken = default);
    Task<Student> UpdateAsync(Student student, CancellationToken cancellationToken = default);
    Task DeleteAsync(Student student, CancellationToken cancellationToken = default);
}
