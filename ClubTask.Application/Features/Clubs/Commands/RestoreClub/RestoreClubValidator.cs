namespace ClubTask.Application.Features.Clubs.Commands.RestoreClub;

public sealed class RestoreClubValidator
{
    public Dictionary<string, string[]> Validate(RestoreClubCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (command.Id == Guid.Empty)
        {
            errors["id"] = ["Enter a non-empty club ID."];
        }

        return errors;
    }
}