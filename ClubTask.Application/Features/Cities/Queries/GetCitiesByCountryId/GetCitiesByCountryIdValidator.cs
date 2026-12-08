namespace ClubTask.Application.Features.Cities.Queries.GetCitiesByCountryId;

public sealed class GetCitiesByCountryIdValidator
{
    public Dictionary<string, string[]> Validate(
        GetCitiesByCountryIdQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.CountryId <= 0)
            errors["countryId"] = ["Enter a positive country ID."];

        if (query.Page is < 1 or > 100_000)
            errors["page"] = ["Page must be between 1 and 100000."];

        if (query.PageSize is < 1 or > 100)
            errors["pageSize"] = ["Page size must be between 1 and 100."];

        if (query.Search?.Trim().Length > 100)
            errors["search"] = ["Search must be 100 characters or fewer."];

        return errors;
    }
}