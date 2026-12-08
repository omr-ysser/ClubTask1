namespace ClubTask.Application.Features.Clubs.Commands.RestoreClub;

public enum RestoreClubStatus
{
    Restored,
    Invalid,
    NotFound,
    AlreadyActive,
    CityUnavailable,
    ImageUnavailable
}

public sealed record RestoreClubResult(
    RestoreClubStatus Status,
    Dictionary<string, string[]>? Errors = null);