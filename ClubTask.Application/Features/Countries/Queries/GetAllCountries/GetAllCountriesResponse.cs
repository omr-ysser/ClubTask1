namespace ClubTask.Application.Features.Countries.Queries.GetAllCountries;

public sealed record CountryListItemDto(
    int Id,
    string Name,
    string Code,
    DateTimeOffset CreatedAtUtc);

public sealed record GetAllCountriesResponse(
    IReadOnlyList<CountryListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);