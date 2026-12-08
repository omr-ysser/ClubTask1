namespace ClubTask.Application.Features.Cities.Queries.GetCitiesByCountryId;

public sealed record GetCitiesByCountryIdQuery(
    int CountryId,
    int Page = 1,
    int PageSize = 20,
    string? Search = null);