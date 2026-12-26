using Laranet.Data.Extensions;
using Laranet.Data.Pagination;
using Laranet.Data.Sorting;
using Laranet.EntityFrameworkCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Nexo.App.Models;
using Nexo.Common;
using Nexo.DbContexts;

namespace Nexo.App.Http.Repository;

/// <summary>
/// Optional repository scaffold. Use it only when the abstraction is justified.
/// </summary>
public sealed class StudentRepository(AppDbContext db) : IStudentRepository
{
    public static readonly string[] SortableProperties = ["Email", "CreatedAt"];
    public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Students
            .FirstOrDefaultAsync(student => student.Id == id, cancellationToken);

    public async Task<PagedResult<Student>> ListAsync(PagedQuery query, CancellationToken cancellationToken = default)
    {
        var sortBy = query.SortBy is not null && SortableProperties.Contains(query.SortBy, StringComparer.OrdinalIgnoreCase) ? query.SortBy : nameof(Student.CreatedAt);

        var direction = query.SortDescending ? SortDirection.Descending : SortDirection.Ascending;

        return await db.Students
        .AsNoTracking()
        .Search(student => student.Email, query.Search)
        .OrderBy(sortBy, SortableProperties, direction)
        .PaginateAsync(
            query.Page,
            query.PageSize,
            PagedQuery.MaxPageSize,
            cancellationToken
        );
    }
    public async Task<Student> CreateAsync(
        Student student,
        CancellationToken cancellationToken = default
    )
    {
        await db.Students.AddAsync(student, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return student;
    }

    public async Task<Student> UpdateAsync(Student student, CancellationToken cancellationToken = default)
    {
        db.Students.Update(student);
        await db.SaveChangesAsync(cancellationToken);

        return student;
    }

    public async Task DeleteAsync(Student student, CancellationToken cancellationToken = default)
    {
        db.Students.Remove(student);
        await db.SaveChangesAsync(cancellationToken);
    }

}
