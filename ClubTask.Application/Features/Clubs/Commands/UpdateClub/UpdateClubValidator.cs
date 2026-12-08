using ClubTask.Application.Features.Clubs.Commands.CreateClub;

namespace ClubTask.Application.Features.Clubs.Commands.UpdateClub;

public sealed class UpdateClubValidator(CreateClubValidator createClubValidator)
{
    public Dictionary<string, string[]> Validate(
        Guid id,
        UpdateClubCommand command)
    {
        var errors = createClubValidator.Validate(new CreateClubCommand(
            command.Name,
            command.LocationUrl,
            command.ContactNumber,
            command.ShowInPoloCamps,
            command.CountryId,
            command.CityId,
            command.DocumentId));

        if (id == Guid.Empty)
        {
            errors["id"] = ["Enter a non-empty club ID."];
        }

        if (command.DocumentId is null)
        {
            errors["documentId"] = ["Select an uploaded image."];
        }

        return errors;
    }
}