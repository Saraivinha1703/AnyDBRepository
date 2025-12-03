using AnyDBRepository.Infrastructure.Data;
using AnyDBRepository.Infrastructure.Providers;
using ApiTest.Contexts;
using ApiTest.Entities;

namespace ApiTest.Repositories;

public sealed class DogRepository(PostgresDbContext context, UserInfoProvider userInfoProvider, ILogger logger) 
	: Repository<Dog, Guid, PostgresDbContext>(context, userInfoProvider, logger);
