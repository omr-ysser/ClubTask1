using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Application.Features.Clubs.Queries.GetClubById;
using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Queries.GetAllClubs;

public sealed class GetAllClubsHandler(
    IAppDbContext db,
    GetAllClubsValidator validator)
{
    public async Task<Result<GetAllClubsResponse>> HandleAsync(
        GetAllClubsQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
            return Result<GetAllClubsResponse>.Failure(Error.Validation(errors));

        var clubs = ApplyFilters(db.Clubs.AsNoTracking(), query);
        var totalCount = await clubs.CountAsync(cancellationToken);

        var items = await ApplySorting(clubs, query)
            .ThenBy(club => club.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(club => new ClubListItemDto(
                club.Id,
                club.Name,
                club.LocationUrl,
                club.ContactNumber,
                club.ShowInPoloCamps,
                club.City == null
                    ? null
                    : new ClubCityDto(club.City.Id, club.City.Name),
                club.City == null
                    ? null
                    : new ClubCountryDto(
                        club.City.Country.Id,
                        club.City.Country.Name,
                        club.City.Country.Code),
                club.Image == null
                    ? null
                    : new ClubImageDto(
                        club.Image.Id,
                        club.Image.FileType,
                        club.Image.ContentType),
                club.CreatedAtUtc,
                club.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<GetAllClubsResponse>.Success(new GetAllClubsResponse(
            items,
            query.Page,
            query.PageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)query.PageSize)));
    }

    private static IQueryable<Club> ApplyFilters(
        IQueryable<Club> clubs,
        GetAllClubsQuery query)
    {
        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            clubs = clubs.Where(club =>
                club.Name.Contains(search) ||
                (club.City != null &&
                    (club.City.Name.Contains(search) ||
                     club.City.Country.Name.Contains(search) ||
                     club.City.Country.Code.Contains(search))));
        }

        if (query.CountryId is int countryId)
            clubs = clubs.Where(club =>
                club.City != null && club.City.CountryId == countryId);

        if (query.CityId is int cityId)
            clubs = clubs.Where(club => club.City != null && club.City.Id == cityId);

        if (query.ShowInPoloCamps is bool showInPoloCamps)
            clubs = clubs.Where(club => club.ShowInPoloCamps == showInPoloCamps);

        if (query.HasImage is bool hasImage)
            clubs = clubs.Where(club => (club.Image != null) == hasImage);

        if (query.CreatedFromUtc is { } from)
            clubs = clubs.Where(club => club.CreatedAtUtc >= from);

        if (query.CreatedToUtc is { } to)
            clubs = clubs.Where(club => club.CreatedAtUtc <= to);

        return clubs;
    }

    private static IOrderedQueryable<Club> ApplySorting(
        IQueryable<Club> clubs,
        GetAllClubsQuery query)
    {
        var descending = string.Equals(
            query.SortDirection.Trim(), "desc", StringComparison.OrdinalIgnoreCase);

        return query.SortBy.Trim().ToLowerInvariant() switch
        {
            "name" => descending
                ? clubs.OrderByDescending(club => club.Name)
                : clubs.OrderBy(club => club.Name),

            "city" => descending
                ? clubs.OrderByDescending(club => club.City == null ? null : club.City.Name)
                : clubs.OrderBy(club => club.City == null ? null : club.City.Name),

            "country" => descending
                ? clubs.OrderByDescending(club => club.City == null ? null : club.City.Country.Name)
                : clubs.OrderBy(club => club.City == null ? null : club.City.Country.Name),

            "updatedatutc" => descending
                ? clubs.OrderByDescending(club => club.UpdatedAtUtc)
                : clubs.OrderBy(club => club.UpdatedAtUtc),

            _ => descending
                ? clubs.OrderByDescending(club => club.CreatedAtUtc)
                : clubs.OrderBy(club => club.CreatedAtUtc)
        };
    }
}