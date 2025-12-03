using Microsoft.EntityFrameworkCore;

namespace AnyDBRepository.Infrastructure.Interfaces;

public interface IRepository<T, TId, TContext> : IDisposable 
	where TId : notnull
	where T : IEntity<TId>
	where TContext : DbContext
{
	Task<List<T>> GetAsync(Func<T, bool> lambda);
	Task<T?> GetByIdAsync(TId id);
	Task<IQueryable<T>> GetQueryableAsync();
	Task<TId> CreateAsync(T entity);
	Task<TId[]> CreateAsync(T[] entities);
	Task<TId> UpdateAsync(T entity);
	Task<TId[]> UpdateAsync(T[] entities);
	Task DeleteAsync(T entity);
	Task DeleteAsync(T[] entities);
	Task<int> DeleteAsync(Func<T, bool> lambda);
	Task<long> CountAsync(Func<T, bool> lambda);
}

public interface IRepository<T, TId, TTenant, TContext> : IDisposable 
	where TId : notnull
	where T : IEntity<TId, TTenant>
	where TContext : DbContext
{
	Task<List<T>> GetAsync(Func<T, bool> lambda);
	Task<T?> GetByIdAsync(TId id);
	Task<IQueryable<T>> GetQueryableAsync();
	Task<TId> CreateAsync(T entity);
	Task<TId[]> CreateAsync(T[] entities);
	Task<TId> UpdateAsync(T entity);
	Task<TId[]> UpdateAsync(T[] entities);
	Task DeleteAsync(T entity);
	Task DeleteAsync(T[] entities);
	Task<int> DeleteAsync(Func<T, bool> lambda);
	Task<long> CountAsync(Func<T, bool> lambda);
}
