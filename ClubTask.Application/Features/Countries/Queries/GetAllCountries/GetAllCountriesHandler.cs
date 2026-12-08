using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Countries.Queries.GetAllCountries;

public sealed class GetAllCountriesHandler(
    IAppDbContext db,
    GetAllCountriesValidator validator)
{
    public async Task<Result<GetAllCountriesResponse>> HandleAsync(
        GetAllCountriesQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
            return Result<GetAllCountriesResponse>.Failure(Error.Validation(errors));

        var countries = db.Countries.AsNoTracking();

        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            var codeSearch = search.ToUpperInvariant();

            countries = countries.Where(country =>
                country.Name.Contains(search) ||
                country.Code.Contains(codeSearch));
        }

        var totalCount = await countries.CountAsync(cancellationToken);

        var descending = string.Equals(
            query.SortDirection.Trim(),
            "desc",
            StringComparison.OrdinalIgnoreCase);

        var ordered = query.SortBy.Trim().ToLowerInvariant() switch
        {
            "code" => descending
                ? countries.OrderByDescending(country => country.Code)
                : countries.OrderBy(country => country.Code),

            "createdatutc" => descending
                ? countries.OrderByDescending(country => country.CreatedAtUtc)
                : countries.OrderBy(country => country.CreatedAtUtc),

            _ => descending
                ? countries.OrderByDescending(country => country.Name)
                : countries.OrderBy(country => country.Name)
        };

        var items = await ordered
            .ThenBy(country => country.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(country => new CountryListItemDto(
                country.Id,
                country.Name,
                country.Code,
                country.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<GetAllCountriesResponse>.Success(
            new GetAllCountriesResponse(
                items,
                query.Page,
                query.PageSize,
                totalCount,
                (int)Math.Ceiling(totalCount / (double)query.PageSize)));
    }
}