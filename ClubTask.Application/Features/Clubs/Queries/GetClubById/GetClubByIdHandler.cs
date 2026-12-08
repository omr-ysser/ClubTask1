using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Queries.GetClubById;

public sealed class GetClubByIdHandler(
    IAppDbContext db,
    GetClubByIdValidator validator)
{
    public async Task<Result<GetClubByIdResponse>> HandleAsync(
        GetClubByIdQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
            return Result<GetClubByIdResponse>.Failure(Error.Validation(errors));

        var club = await db.Clubs
            .AsNoTracking()
            .Where(item => item.Id == query.Id)
            .Select(item => new GetClubByIdResponse(
                item.Id,
                item.Name,
                item.LocationUrl,
                item.ContactNumber,
                item.ShowInPoloCamps,
                item.City == null
                    ? null
                    : new ClubCityDto(item.City.Id, item.City.Name),
                item.City == null
                    ? null
                    : new ClubCountryDto(
                        item.City.Country.Id,
                        item.City.Country.Name,
                        item.City.Country.Code),
                item.Image == null
                    ? null
                    : new ClubImageDto(
                        item.Image.Id,
                        item.Image.FileType,
                        item.Image.ContentType),
                item.CreatedAtUtc,
                item.CreatedByAccountId,
                item.UpdatedAtUtc,
                item.UpdatedByAccountId))
            .SingleOrDefaultAsync(cancellationToken);

        return club is null
            ? Result<GetClubByIdResponse>.Failure(
                Error.NotFound("clubs.not_found", "Club not found."))
            : Result<GetClubByIdResponse>.Success(club);
    }
}