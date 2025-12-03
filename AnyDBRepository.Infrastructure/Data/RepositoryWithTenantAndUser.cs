using AnyDBRepository.Infrastructure.Exceptions;
using AnyDBRepository.Infrastructure.Interfaces;
using AnyDBRepository.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;

namespace AnyDBRepository.Infrastructure.Data;

public abstract class Repository<T, TId, TSub, TTenant, TContext>(
		TContext context,
		UserInfoProvider userInfoProvider,
		ILogger logger
	)
	: IRepository<T, TId, TTenant, TContext>
	where TId : notnull
	where T : class, IEntity<TId, TTenant>
	where TContext : DbContext
{
	private readonly DbSet<T> _dataSet = context.Set<T>();
	private readonly UserInfoProvider _userInfoProvider = userInfoProvider;
	private readonly ILogger _logger = logger;

	public virtual Task<List<T>> GetAsync(Func<T, bool> lambda)
	{
		try
		{
			List<T> result;
			IUserInfo<TSub, TTenant>? userInfo = _userInfoProvider.GetUserInformation<TSub, TTenant>();

			if (userInfo is not null)
			{
				result = [.. _dataSet
				.Where(e => e.TenantId != null && e.TenantId.Equals(userInfo.TenantId))
				.Where(lambda)];
			}
			else
			{
				result = [.. _dataSet.Where(lambda)];
			}

			return Task.FromResult(result);
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("read");
		}
	}

	public virtual async Task<T?> GetByIdAsync(TId id)
	{
		try
		{
			T? entity;
			entity = await _dataSet.FindAsync(id);
			return entity;
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("read");
		}
	}

	public virtual Task<IQueryable<T>> GetQueryableAsync()
	{
		try
		{
			IUserInfo<TSub, TTenant>? userInfo = _userInfoProvider.GetUserInformation<TSub, TTenant>();

			if (userInfo is not null)
			{
				return Task.FromResult(_dataSet.AsQueryable().Where(e => e.TenantId != null && e.TenantId.Equals(userInfo.TenantId)));
			}

			return Task.FromResult(_dataSet.AsQueryable());
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("read");
		}
	}

	public virtual async Task<TId> CreateAsync(T entity)
	{
		try
		{
			EntityEntry<T> result = await _dataSet.AddAsync(entity);
			_logger.LogInformation("One {EntityType} was created successfully!", typeof(T).FullName);
			return result.Entity.Id;
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("create");
		}
	}

	public virtual async Task<TId[]> CreateAsync(T[] entities)
	{
		try
		{
			await _dataSet.AddRangeAsync(entities);
			_logger.LogInformation("Many {EntityType} were created successfully!", typeof(T).FullName);
			return [.. entities.Select(e => e.Id)];
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("create");
		}
	}

	public virtual Task<TId> UpdateAsync(T entity)
	{
		try
		{
			EntityEntry<T> result = _dataSet.Update(entity);
			_logger.LogInformation("One {EntityType} was updated successfully!", typeof(T).FullName);
			return Task.FromResult(entity.Id);
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("update");
		}
	}

	public virtual Task<TId[]> UpdateAsync(T[] entities)
	{
		try
		{
			_dataSet.UpdateRange(entities);
			_logger.LogInformation("Many {EntityType} were updated successfully!", typeof(T).FullName);
			return Task.FromResult<TId[]>([.. entities.Select(e => e.Id)]);
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("update");
		}
	}

	public virtual Task DeleteAsync(T entity)
	{
		try
		{
			_dataSet.Remove(entity);
			_logger.LogInformation("One {EntityType} was deleted successfully!", typeof(T).FullName);
			return Task.CompletedTask;
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("delete");
		}
	}

	public virtual Task DeleteAsync(T[] entities)
	{
		try
		{
			_dataSet.RemoveRange(entities);
			_logger.LogInformation("Many {EntityType} were deleted successfully!", typeof(T).FullName);
			return Task.CompletedTask;
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("delete");
		}
	}

	public virtual async Task<int> DeleteAsync(Func<T, bool> lambda)
	{
		try
		{
			int result;
			IUserInfo<TSub, TTenant>? userInfo = _userInfoProvider.GetUserInformation<TSub, TTenant>();

			if (userInfo is not null)
			{
				result = await _dataSet
					.Where(e => e.TenantId != null && e.TenantId.Equals(userInfo.TenantId) && lambda(e))
					.ExecuteDeleteAsync();
			}
			else
			{
				result = await _dataSet
					.Where(e => lambda(e))
					.ExecuteDeleteAsync();
			}

			_logger.LogInformation("One or more {EntityType} were deleted successfully!", typeof(T).FullName);
			return result;
		}
		catch (Exception ex)
		{
			_logger.LogError("Error during {EntityType} GetQueryableAsync: {Message}", typeof(T).FullName, ex.Message);
			throw new AnyDBRepositoryCrudException("delete");
		}
	}

	public virtual Task<long> CountAsync(Func<T, bool> lambda)
	{
		return _dataSet.Where(e => lambda(e)).LongCountAsync();
	}

	public virtual void Dispose()
	{
		GC.SuppressFinalize(this);
	}
}
