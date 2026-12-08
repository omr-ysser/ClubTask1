namespace ClubTask.Application.Features.Countries.Commands.AddCountry;

public sealed record AddCountryResponse(
    int Id,
    string Name,
    string Code,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId);