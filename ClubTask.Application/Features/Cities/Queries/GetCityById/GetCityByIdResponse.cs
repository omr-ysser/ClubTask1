namespace ClubTask.Application.Features.Cities.Queries.GetCityById;

public sealed record GetCityByIdResponse(
    int Id,
    string Name,
    int CountryId,
    string CountryName,
    string CountryCode,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId,
    DateTimeOffset? UpdatedAtUtc,
    Guid? UpdatedByAccountId);