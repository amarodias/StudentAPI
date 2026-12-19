using StudentAPI.Models;

namespace StudentAPI.Repositories;

public interface IGenericRepository<TEntity> where TEntity : class, IEntity
{
    Task<IEnumerable<TEntity>> FindAll(CancellationToken cancellationToken = default);
    Task<TEntity?> Find(int id, CancellationToken cancellationToken = default);
    Task<TEntity> Create(TEntity entity, CancellationToken cancellationToken = default);
    Task<TEntity?> Update(int id, TEntity entity, CancellationToken cancellationToken = default);
    Task<bool> Delete(int id, CancellationToken cancellationToken = default);
}
