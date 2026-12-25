using Nexo.App.Models;
using Microsoft.EntityFrameworkCore;

namespace Nexo.DbContexts;

/// <summary>
/// One file per DbSet keeps the context from becoming the file everyone edits.
/// </summary>
public sealed partial class AppDbContext
{
    public DbSet<Student> Students => Set<Student>();
}
