using AnyDBRepository.Infrastructure.Data;
using AnyDBRepository.Infrastructure.Providers;
using ApiTest.Contexts;
using ApiTest.Entities;

namespace ApiTest.Repositories;

public sealed class CatRepository(PostgresDbContext context, UserInfoProvider userInfoProvider, ILogger logger) 
	: Repository<Cat, Guid, PostgresDbContext>(context, userInfoProvider, logger);

