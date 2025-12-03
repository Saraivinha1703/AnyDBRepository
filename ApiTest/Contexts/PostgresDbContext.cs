using ApiTest.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiTest.Contexts;

public sealed class PostgresDbContext : DbContext {

	public PostgresDbContext() {}

	public PostgresDbContext(DbContextOptions<PostgresDbContext> options) : base(options) {}

	public DbSet<Dog> Dogs { get; set; }
	public DbSet<Cat> Cats { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
		optionsBuilder.UseNpgsql("Host=postgresdb;Port=5432;Database=pets;Username=postgres;Password=postgres;Include Error Detail=true");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
		modelBuilder.Entity<Dog>();
		modelBuilder.Entity<Cat>();
    }
}
