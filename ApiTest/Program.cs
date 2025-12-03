using AnyDBRepository.Infrastructure.Configurations;
using AnyDBRepository.Infrastructure.Interfaces;
using ApiTest.Contexts;
using ApiTest.Entities;
using ApiTest.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddDbContext<MongoDbContext>(
// 	options => options.UseMongoDB(builder.Configuration.GetConnectionString("MongoDB")
// 		?? throw new Exception("Missing connection string 'MongoDB'"), "pets"));
// 
// builder.Services.ConfigureInfrastructure<MongoDbContext>();

builder.Services.AddDbContext<PostgresDbContext>(
	options => options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQL")
		?? throw new Exception("Missing connection string 'PostgreSQL'")));

builder.Services.ConfigureInfrastructure<PostgresDbContext>();

builder.Services.AddScoped<DogRepository>();
builder.Services.AddScoped<CatRepository>();

var app = builder.Build();

app.MapGet(
		"/",
		async (
			[FromServices]
			DogRepository dogRepository,
			[FromServices]
			CatRepository catRepository,
			[FromServices]
			IUnitOfWork unitOfWork
		) =>
		{
			Cat[] cats = [
				new("George", "This is a lovely cat."),	
				new("Michael", "This is an old cat."),	
				new("Marvin", "This is a lovely cat."),	
				new("Gaye", "This is an old cat."),	
			];

			Dog[] dogs = [
				new("Foo", "Dogs are cool."),
				new("Fighters", "and a bit crazy."),
				new("Creedence", "Dogs are cool."),
				new("Clearwater", "and a bit crazy."),
			];

			await catRepository.CreateAsync(cats);
			await dogRepository.CreateAsync(dogs);

			await unitOfWork.SaveChangesAsync();
		});

app.Run();
