using System.Linq.Expressions;
using SpriteGame.Domain.Entities;

namespace SpriteGame.Persistence.Repositories;

public interface IEntityRepository<T> where T : class, IEntity
{
    Guid Add(T entity);
    
    void AddRange(IEnumerable<T> entities);
    
    Task<T?> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>>? include = null);

    Task<List<T>> GetByExpressionAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>>? include = null
    );

    Task<List<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null);
    
    void Delete(T entity);
    
    void DeleteRange(IEnumerable<T> entities);

    void Update(T entity);
    
    Task SaveChangesAsync(CancellationToken ct = default);
}
