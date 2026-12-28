using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SpriteGame.Domain.Entities;

namespace SpriteGame.Persistence.Repositories;

public class EntityRepository<T>(SpriteGameDbContext dbContext) : IEntityRepository<T> where T : class, IEntity
{
    public Guid Add(T entity)
    {
        var addedEntity = dbContext.Add(entity);
        return addedEntity.Entity.Id;
    }
    
    public void AddRange(IEnumerable<T> entities)
    {
        dbContext.AddRange(entities);
    }
    
    /// <summary>
    /// Get a single T entity by id
    /// </summary>
    /// <param name="id">Guid id to match</param>
    /// <param name="include">Optional eager loading, e.g. q => q.Include(x => x.Children).ThenInclude(c => c.Items)</param>
    public async Task<T?> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>>? include = null)
    {
        var query = BuildQuery(include);
        return await query.SingleOrDefaultAsync(entity => entity.Id == id);
    }

    /// <summary>
    /// Get a list of T entities by a filter expression
    /// </summary>
    /// <param name="predicate">entity => entity.property == value</param>
    /// <param name="include">Optional eager loading, e.g. q => q.Include(x => x.Children).ThenInclude(c => c.Items)</param>
    public Task<List<T>> GetByExpressionAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>>? include = null)
    {
        var query = BuildQuery(include);
        return query.Where(predicate).ToListAsync();
    }

    /// <summary>
    /// Get all known T entities
    /// </summary>
    /// <param name="include">Optional eager loading, e.g. q => q.Include(x => x.Children).ThenInclude(c => c.Items)</param>
    public async Task<List<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null)
    {
        var query = BuildQuery(include);
        return await query.ToListAsync();
    }

    public void Delete(T entity)
    {
        dbContext.Set<T>().Remove(entity);
    }

    public void DeleteRange(IEnumerable<T> entities)
    {
        dbContext.Set<T>().RemoveRange(entities);
    }

    public void Update(T entity)
    {
        dbContext.Set<T>().Update(entity);
    }
    
    public async Task SaveChangesAsync(CancellationToken ct = default)
    { 
        await dbContext.SaveChangesAsync(ct);
    }
    
    private IQueryable<T> BuildQuery(Func<IQueryable<T>, IQueryable<T>>? include)
    {
        IQueryable<T> query = dbContext.Set<T>();
        return include is null ? query : include(query);
    }
}
