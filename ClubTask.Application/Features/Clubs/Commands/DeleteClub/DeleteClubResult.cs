namespace ClubTask.Application.Features.Clubs.Commands.DeleteClub;

public enum DeleteClubStatus
{
    Deleted,
    Invalid,
    NotFound
}

public sealed record DeleteClubResult(
    DeleteClubStatus Status,
    Dictionary<string, string[]>? Errors = null);