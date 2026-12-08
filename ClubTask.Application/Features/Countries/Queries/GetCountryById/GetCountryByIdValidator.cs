namespace ClubTask.Application.Features.Countries.Queries.GetCountryById;

public sealed class GetCountryByIdValidator
{
    public Dictionary<string, string[]> Validate(GetCountryByIdQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id <= 0)
        {
            errors["id"] = ["Enter a positive country ID."];
        }

        return errors;
    }
}