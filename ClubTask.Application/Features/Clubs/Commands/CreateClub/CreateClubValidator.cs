using System.Text.RegularExpressions;

namespace ClubTask.Application.Features.Clubs.Commands.CreateClub;

public sealed class CreateClubValidator
{
    public Dictionary<string, string[]> Validate(CreateClubCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        var name = command.Name?.Trim();
        var locationUrl = command.LocationUrl?.Trim();
        var contactNumber = command.ContactNumber?.Trim();

        if (string.IsNullOrEmpty(name) || name.Length > 150)
        {
            errors["name"] =
                ["Enter a club name of up to 150 characters."];
        }

        if (string.IsNullOrEmpty(locationUrl) ||
            locationUrl.Length > 2048 ||
            !Uri.TryCreate(locationUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https") ||
            string.IsNullOrWhiteSpace(uri.Host))
        {
            errors["locationUrl"] =
                ["Enter a valid HTTP or HTTPS URL of up to 2048 characters."];
        }

        if (!string.IsNullOrEmpty(contactNumber) &&
            !Regex.IsMatch(contactNumber, @"\A\+[1-9][0-9]{1,14}\z"))
        {
            errors["contactNumber"] =
                ["Use an international phone number, such as +201001234567."];
        }

        if (command.ShowInPoloCamps is null)
        {
            errors["showInPoloCamps"] = ["Choose Yes or No."];
        }

        if (command.CountryId is null or <= 0)
        {
            errors["countryId"] = ["Select a country."];
        }

        if (command.CityId is null or <= 0)
        {
            errors["cityId"] = ["Select a city."];
        }

        if (command.DocumentId == Guid.Empty)
        {
            errors["documentId"] =
                ["Enter a valid document ID, or omit it to create the club without an image."];
        }

        return errors;
    }
}