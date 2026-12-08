using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Commands.CreateClub;

public sealed class CreateClubHandler(
    IAppDbContext db,
    CreateClubValidator validator,
    ClubRelationsValidator relations)
{
    public async Task<Result<CreateClubResponse>> HandleAsync(
        CreateClubCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(command);

        if (errors.Count > 0)
            return Result<CreateClubResponse>.Failure(Error.Validation(errors));

        var relationResult = await relations.ValidateAsync(
            command.CountryId!.Value,
            command.CityId!.Value,
            command.DocumentId,
            null,
            cancellationToken);

        if (!relationResult.IsSuccess)
            return Result<CreateClubResponse>.Failure(relationResult.Error!);

        var location = relationResult.Value;

        var club = new Club
        {
            Name = command.Name!.Trim(),
            LocationUrl = command.LocationUrl!.Trim(),
            ContactNumber = string.IsNullOrWhiteSpace(command.ContactNumber)
                ? null
                : command.ContactNumber.Trim(),
            ShowInPoloCamps = command.ShowInPoloCamps!.Value,
            CityId = location.CityId,
            ImageDocumentId = command.DocumentId
        };

        db.Clubs.Add(club);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (command.DocumentId is Guid imageId &&
                await relations.IsImageLinkedAsync(imageId, null, cancellationToken))
            {
                return Result<CreateClubResponse>.Failure(
                    ClubRelationsValidator.ImageAlreadyLinked());
            }

            throw;
        }

        return Result<CreateClubResponse>.Success(new CreateClubResponse(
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
            club.ImageDocumentId,
            club.IsDeleted,
            club.CreatedAtUtc,
            club.CreatedByAccountId));
    }
}