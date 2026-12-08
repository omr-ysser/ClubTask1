using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ClubDocument = ClubTask.Domain.Entities.Document;

namespace ClubTask.Application.Abstractions.Persistence;

public interface IAppDbContext
{
    DbSet<Club> Clubs { get; }
    DbSet<ClubDocument> Documents { get; }
    DbSet<Country> Countries { get; }
    DbSet<City> Cities { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}