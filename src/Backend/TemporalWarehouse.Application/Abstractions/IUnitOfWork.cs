namespace TemporalWarehouse.Application.Abstractions;

/// <summary>
/// Coordinates committing changes made through repositories in a single unit of work.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}


