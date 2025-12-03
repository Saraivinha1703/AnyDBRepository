using AnyDBRepository.Infrastructure.Interfaces;

namespace AnyDBRepository.Infrastructure.Data;

public abstract class BaseEntity<TId>(TId id) : IEntity<TId>
	where TId : notnull
{

	public BaseEntity(TId id, TId? tenantId) : this(id) 
	{
		TenantId = tenantId;
	}

	public TId Id { get; set; } = id;
	public TId? TenantId { get; set; }
}

public abstract class BaseEntity<TId, TTenant>(TId id) : IEntity<TId, TTenant>
	where TId : notnull
{
	public BaseEntity(TId id, TTenant? tenantId) : this(id)
	{
		TenantId = tenantId;
	}

	public TId Id { get; set; } = id;
	public TTenant? TenantId { get; set; }
}
