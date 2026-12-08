namespace ClubTask.Application.Features.Clubs.Commands.UpdateClub;

public sealed record UpdateClubCommand(
    string? Name,
    string? LocationUrl,
    string? ContactNumber,
    bool? ShowInPoloCamps,
    int? CountryId,
    int? CityId,
    Guid? DocumentId);