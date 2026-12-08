using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Commands.UpdateClub;

public sealed class UpdateClubHandler(
    IAppDbContext db,
    UpdateClubValidator validator,
    ClubRelationsValidator relations)
{
    public async Task<Result<UpdateClubResponse>> HandleAsync(
        Guid id,
        UpdateClubCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(id, command);

        if (errors.Count > 0)
            return Result<UpdateClubResponse>.Failure(Error.Validation(errors));

        var club = await db.Clubs.SingleOrDefaultAsync(
            item => item.Id == id, cancellationToken);

        if (club is null)
        {
            return Result<UpdateClubResponse>.Failure(
                Error.NotFound("clubs.not_found", "Club not found."));
        }

        var imageId = command.DocumentId!.Value;

        var relationResult = await relations.ValidateAsync(
            command.CountryId!.Value,
            command.CityId!.Value,
            imageId,
            id,
            cancellationToken);

        if (!relationResult.IsSuccess)
            return Result<UpdateClubResponse>.Failure(relationResult.Error!);

        var location = relationResult.Value;

        club.Name = command.Name!.Trim();
        club.LocationUrl = command.LocationUrl!.Trim();
        club.ContactNumber = string.IsNullOrWhiteSpace(command.ContactNumber)
            ? null
            : command.ContactNumber.Trim();
        club.ShowInPoloCamps = command.ShowInPoloCamps!.Value;
        club.CityId = location.CityId;
        club.ImageDocumentId = imageId;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await relations.IsImageLinkedAsync(imageId, id, cancellationToken))
            {
                return Result<UpdateClubResponse>.Failure(
                    ClubRelationsValidator.ImageAlreadyLinked());
            }

            throw;
        }

        return Result<UpdateClubResponse>.Success(new UpdateClubResponse(
            club.Id,
            club.Name,
            club.LocationUrl,
            club.ContactNumber,
            club.ShowInPoloCamps,
            location.CountryId,
            location.CountryName,
            location.CountryCode,
            location.CityId,
            location.CityName,
            imageId,
            club.CreatedAtUtc,
            club.CreatedByAccountId,
            club.UpdatedAtUtc,
            club.UpdatedByAccountId));
    }
}