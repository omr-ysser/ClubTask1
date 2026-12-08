using System.Text.RegularExpressions;

namespace ClubTask.Application.Features.Countries.Commands.AddCountry;

public sealed class AddCountryValidator
{
    public Dictionary<string, string[]> Validate(AddCountryCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(command.Name) ||
            command.Name.Trim().Length > 100)
        {
            errors["name"] = ["Enter a country name of up to 100 characters."];
        }

        if (string.IsNullOrWhiteSpace(command.Code) ||
            !Regex.IsMatch(command.Code.Trim(), @"\A[A-Za-z]{2}\z"))
        {
            errors["code"] = ["Enter a two-letter country code, such as EG."];
        }

        return errors;
    }
}