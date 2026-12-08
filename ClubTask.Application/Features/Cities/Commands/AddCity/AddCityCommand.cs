namespace ClubTask.Application.Features.Cities.Commands.AddCity;

public sealed record AddCityCommand(
    string? Name,
    int? CountryId);