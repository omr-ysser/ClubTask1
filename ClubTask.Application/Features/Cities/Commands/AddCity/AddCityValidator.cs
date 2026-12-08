namespace ClubTask.Application.Features.Cities.Commands.AddCity;

public sealed class AddCityValidator
{
    public Dictionary<string, string[]> Validate(AddCityCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(command.Name) ||
            command.Name.Trim().Length > 100)
        {
            errors["name"] = ["Enter a city name of up to 100 characters."];
        }

        if (command.CountryId is null or <= 0)
        {
            errors["countryId"] = ["Select a valid country ID."];
        }

        return errors;
    }
}