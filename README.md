# About this project

I just made this to abstract the repository pattern and access data with any database.
You can use the repository as long as your database context inherits from Entity Framework's DbContext class.

This is a generic repository with an abstraction that you need to inherit in order to have access to the repository methods.
It is also Multi-Tenant ready:

```csharp
using AnyDBRepository.Infrastructure.Data;
using AnyDBRepository.Infrastructure.Providers;
using ApiTest.Data;
using ApiTest.Entities;

namespace ApiTest.Repositories;

public class DogRepository(PostgresDbContext context, UserInfoProvider userInfoProvider, ILogger logger) 
	: Repository<Dog, Guid, PostgresDbContext>(context, userInfoProvider, logger);
```

If you want to test this project you can just clone it and run the docker compose, then open the `localhost:5000`, 
This should insert data in the database as soon as you open this url in the browser. You can check my running
`docker exec -it postgresdb psql -d pets -U postgres -W` and then provide the `postgres` password.

If you are using MongoDB you can run `docker exec -it mongo1 mongosh --port 2717`.
