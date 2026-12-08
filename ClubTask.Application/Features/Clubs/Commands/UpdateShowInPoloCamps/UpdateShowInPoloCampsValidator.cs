namespace ClubTask.Application.Features.Clubs.Commands.UpdateShowInPoloCamps;

public sealed class UpdateShowInPoloCampsValidator
{
    public Dictionary<string, string[]> Validate(
        Guid id,
        UpdateShowInPoloCampsCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (id == Guid.Empty)
        {
            errors["id"] = ["Enter a non-empty club ID."];
        }

        if (command.ShowInPoloCamps is null)
        {
            errors["showInPoloCamps"] = ["Choose Yes or No."];
        }

        return errors;
    }
}