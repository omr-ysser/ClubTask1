namespace ClubTask.Application.Features.Clubs.Commands.UpdateShowInPoloCamps;

public enum UpdateShowInPoloCampsStatus
{
    Success,
    Invalid,
    NotFound
}

public sealed record UpdateShowInPoloCampsResult(
    UpdateShowInPoloCampsStatus Status,
    Dictionary<string, string[]>? Errors = null);