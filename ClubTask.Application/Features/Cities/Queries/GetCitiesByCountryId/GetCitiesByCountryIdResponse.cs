namespace ClubTask.Application.Features.Cities.Queries.GetCitiesByCountryId;

public sealed record CityListItemDto(int Id, string Name);

public sealed record GetCitiesByCountryIdResponse(
    int CountryId,
    IReadOnlyList<CityListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);