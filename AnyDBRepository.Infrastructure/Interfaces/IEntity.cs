namespace AnyDBRepository.Infrastructure.Interfaces;

public interface IEntity<TId>
	where TId : notnull
{
	TId Id { get; set; }
	TId? TenantId { get; set; }
}

public interface IEntity<TId, TTenant>
	where TId : notnull
{
	TId Id { get; set; }
	TTenant? TenantId { get; set; }
}
