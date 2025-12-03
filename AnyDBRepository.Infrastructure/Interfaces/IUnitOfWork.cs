namespace AnyDBRepository.Infrastructure.Interfaces;

public interface IUnitOfWork
{
	Task<int> SaveChangesAsync();
}
