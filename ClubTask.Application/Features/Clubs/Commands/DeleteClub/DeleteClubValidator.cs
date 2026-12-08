namespace ClubTask.Application.Features.Clubs.Commands.DeleteClub;

public sealed class DeleteClubValidator
{
    public Dictionary<string, string[]> Validate(DeleteClubCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (command.Id == Guid.Empty)
        {
            errors["id"] = ["Enter a non-empty club ID."];
        }

        return errors;
    }
}