namespace ClubTask.Application.Features.Clubs.Commands.CreateClub;

public sealed record CreateClubCommand(
    string? Name,
    string? LocationUrl,
    string? ContactNumber,
    bool? ShowInPoloCamps,
    int? CountryId,
    int? CityId,
    Guid? DocumentId = null);