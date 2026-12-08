using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Commands;

public sealed record ClubLocation(
    int CountryId,
    string CountryName,
    string CountryCode,
    int CityId,
    string CityName);

public sealed class ClubRelationsValidator(IAppDbContext db)
{
    public async Task<Result<ClubLocation>> ValidateAsync(
        int countryId,
        int cityId,
        Guid? documentId,
        Guid? excludedClubId,
        CancellationToken cancellationToken)
    {
        var country = await db.Countries
            .AsNoTracking()
            .Where(item => item.Id == countryId)
            .Select(item => new { item.Id, item.Name, item.Code })
            .SingleOrDefaultAsync(cancellationToken);

        if (country is null)
        {
            return Result<ClubLocation>.Failure(Error.Validation(
                "countryId", "The selected country does not exist."));
        }

        var city = await db.Cities
            .AsNoTracking()
            .Where(item => item.Id == cityId && item.CountryId == countryId)
            .Select(item => new { item.Id, item.Name })
            .SingleOrDefaultAsync(cancellationToken);

        if (city is null)
        {
            return Result<ClubLocation>.Failure(Error.Validation(
                "cityId", "Select an active city that belongs to the selected country."));
        }

        if (documentId is Guid imageId)
        {
            var fileType = await db.Documents
                .AsNoTracking()
                .Where(document => document.Id == imageId)
                .Select(document => (DocumentFileType?)document.FileType)
                .SingleOrDefaultAsync(cancellationToken);

            if (fileType is null)
            {
                return Result<ClubLocation>.Failure(Error.Validation(
                    "documentId", "The selected document does not exist."));
            }

            if (fileType is not (
                DocumentFileType.Png or
                DocumentFileType.Jpeg or
                DocumentFileType.Webp))
            {
                return Result<ClubLocation>.Failure(Error.Validation(
                    "documentId", "Select a PNG, JPEG, or WEBP image."));
            }

            if (await IsImageLinkedAsync(imageId, excludedClubId, cancellationToken))
                return Result<ClubLocation>.Failure(ImageAlreadyLinked());
        }

        return Result<ClubLocation>.Success(new ClubLocation(
            country.Id, country.Name, country.Code, city.Id, city.Name));
    }

    public Task<bool> IsImageLinkedAsync(
        Guid documentId,
        Guid? excludedClubId,
        CancellationToken cancellationToken)
    {
        var clubs = db.Clubs.IgnoreQueryFilters()
            .Where(club => club.ImageDocumentId == documentId);

        if (excludedClubId is Guid clubId)
            clubs = clubs.Where(club => club.Id != clubId);

        return clubs.AnyAsync(cancellationToken);
    }

    public static Error ImageAlreadyLinked() =>
        Error.Conflict(
            "clubs.image_already_linked",
            "This image is already linked to a club.");
}