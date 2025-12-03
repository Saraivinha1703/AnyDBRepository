using AnyDBRepository.Infrastructure.Data;
using AnyDBRepository.Infrastructure.Interfaces;
using AnyDBRepository.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AnyDBRepository.Infrastructure.Configurations;

public static class InfrastructureConfiguration
{
	public static void ConfigureInfrastructure<TContext>(this IServiceCollection services) where TContext : DbContext
	{
		using ILoggerFactory factory = LoggerFactory.Create(b => b.AddConsole());
        ILogger logger = factory.CreateLogger("Program");
        services.AddSingleton(logger);
		
		services.AddHttpContextAccessor();
		services.AddScoped<IUnitOfWork, UnitOfWork<TContext>>();
		services.AddScoped<UserInfoProvider>();
	}
}
