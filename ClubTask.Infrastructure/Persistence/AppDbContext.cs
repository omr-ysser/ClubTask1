using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ClubDocument = ClubTask.Domain.Entities.Document;

namespace ClubTask.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
{
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<ClubDocument> Documents => Set<ClubDocument>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}