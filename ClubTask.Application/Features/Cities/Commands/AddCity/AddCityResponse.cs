namespace ClubTask.Application.Features.Cities.Commands.AddCity;

public sealed record AddCityResponse(
    int Id,
    string Name,
    int CountryId,
    string CountryName,
    string CountryCode,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId);