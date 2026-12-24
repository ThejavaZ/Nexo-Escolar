using NexoEscolar.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NexoEscolar.Database.Configurations;

/// <summary>
/// Table shape for <see cref="Student"/>. Discovered by
/// <c>ApplyConfigurationsFromAssembly</c>.
/// </summary>
public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasIndex(entity => entity.UUID)
            .IsUnique();
    }
}
