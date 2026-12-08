namespace ClubTask.Application.Features.Cities.Queries.GetCityById;

public sealed class GetCityByIdValidator
{
    public Dictionary<string, string[]> Validate(GetCityByIdQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id <= 0)
        {
            errors["id"] = ["Enter a positive city ID."];
        }

        return errors;
    }
}