using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Cities.Queries.GetCitiesByCountryId;

public sealed class GetCitiesByCountryIdHandler(
    IAppDbContext db,
    GetCitiesByCountryIdValidator validator)
{
    public async Task<Result<GetCitiesByCountryIdResponse>> HandleAsync(
        GetCitiesByCountryIdQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
        {
            return Result<GetCitiesByCountryIdResponse>.Failure(
                Error.Validation(errors));
        }

        var countryExists = await db.Countries.AnyAsync(
            country => country.Id == query.CountryId,
            cancellationToken);

        if (!countryExists)
        {
            return Result<GetCitiesByCountryIdResponse>.Failure(
                Error.NotFound("countries.not_found", "Country not found."));
        }

        var cities = db.Cities
            .AsNoTracking()
            .Where(city => city.CountryId == query.CountryId);

        if (query.Search?.Trim() is { Length: > 0 } search)
            cities = cities.Where(city => city.Name.Contains(search));

        var totalCount = await cities.CountAsync(cancellationToken);

        var items = await cities
            .OrderBy(city => city.Name)
            .ThenBy(city => city.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(city => new CityListItemDto(city.Id, city.Name))
            .ToListAsync(cancellationToken);

        return Result<GetCitiesByCountryIdResponse>.Success(
            new GetCitiesByCountryIdResponse(
                query.CountryId,
                items,
                query.Page,
                query.PageSize,
                totalCount,
                (int)Math.Ceiling(totalCount / (double)query.PageSize)));
    }
}