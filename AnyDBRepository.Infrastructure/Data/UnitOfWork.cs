using AnyDBRepository.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AnyDBRepository.Infrastructure.Data;

public class UnitOfWork<TContext>(TContext context) : IUnitOfWork where TContext : DbContext
{
	private readonly DbContext _context = context;

    public async Task<int> SaveChangesAsync()
    	=> await _context.SaveChangesAsync();
}
