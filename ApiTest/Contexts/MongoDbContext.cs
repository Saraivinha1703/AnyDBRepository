using ApiTest.Entities;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace ApiTest.Contexts;

public sealed class MongoDbContext(DbContextOptions<MongoDbContext> options) : DbContext(options) {
	public DbSet<Dog> Dogs { get; set; }
	public DbSet<Cat> Cats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
		modelBuilder.Entity<Dog>().ToCollection("dogs");
		modelBuilder.Entity<Cat>().ToCollection("cats");
    }
}
