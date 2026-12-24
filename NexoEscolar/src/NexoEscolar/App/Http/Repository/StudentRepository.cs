using Microsoft.EntityFrameworkCore;
using NexoEscolar.App.Models;
using NexoEscolar.DbContexts;

namespace NexoEscolar.App.Http.Repository;

/// <summary>
/// Optional repository scaffold. Use it only when the abstraction is justified.
/// </summary>
public sealed class StudentRepository(AppDbContext db) : IStudentRepository
{
    public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Students
            .FirstOrDefaultAsync(student => student.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Student>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Students
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .ToListAsync(cancellationToken);

    public async Task DeleteAsync(Student student, CancellationToken cancellationToken = default)
    {
        // The Laranet soft-delete interceptor turns this into an UPDATE that sets
        // IsDeleted and DeletedAt instead of removing the row.
        db.Students.Remove(student);
        await db.SaveChangesAsync(cancellationToken);
    }
}
