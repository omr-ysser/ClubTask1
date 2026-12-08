using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Commands.RestoreClub;

public sealed class RestoreClubHandler(
    IAppDbContext db,
    RestoreClubValidator validator)
{
    public async Task<Result<Unit>> HandleAsync(
        RestoreClubCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(command);

        if (errors.Count > 0)
            return Result<Unit>.Failure(Error.Validation(errors));

        var club = await db.Clubs
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(
                item => item.Id == command.Id, cancellationToken);

        if (club is null)
        {
            return Result<Unit>.Failure(
                Error.NotFound("clubs.not_found", "Club not found."));
        }

        if (!club.IsDeleted)
        {
            return Result<Unit>.Failure(Error.Conflict(
                "clubs.already_active", "This club is already active."));
        }

        if (club.CityId is int cityId &&
            !await db.Cities.AnyAsync(city => city.Id == cityId, cancellationToken))
        {
            return Result<Unit>.Failure(Error.Conflict(
                "clubs.city_unavailable", "The club's city or country is no longer active."));
        }

        if (club.ImageDocumentId is Guid documentId)
        {
            var imageAvailable = await db.Documents.AnyAsync(
                document => document.Id == documentId &&
                    (document.FileType == DocumentFileType.Png ||
                     document.FileType == DocumentFileType.Jpeg ||
                     document.FileType == DocumentFileType.Webp),
                cancellationToken);

            if (!imageAvailable)
            {
                return Result<Unit>.Failure(Error.Conflict(
                    "clubs.image_unavailable", "The club's image is no longer available."));
            }
        }

        club.IsDeleted = false;
        club.DeletedAtUtc = null;
        club.DeletedByAccountId = null;

        await db.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}