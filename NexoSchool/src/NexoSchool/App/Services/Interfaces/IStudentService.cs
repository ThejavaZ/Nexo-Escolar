using Laranet.Data.Pagination;
using Nexo.App.Models;
using Nexo.Common;

namespace Nexo.App.Services.Interfaces;

public interface IStudentService
{
    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResult<Student>> ListAsync(PagedQuery query, CancellationToken cancellationToken = default);

    Task<Student> CreateAsync(
        string name,
        string lastName,
        string email,
        CancellationToken cancellationToken = default);

    Task<Student> UpdateAsync(
        int id,
        string name,
        string lastName,
        string email,
        bool status,
        CancellationToken cancellationToken = default
    );
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
