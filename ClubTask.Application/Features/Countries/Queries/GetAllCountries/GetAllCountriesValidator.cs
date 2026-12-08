namespace ClubTask.Application.Features.Countries.Queries.GetAllCountries;

public sealed class GetAllCountriesValidator
{
    public Dictionary<string, string[]> Validate(GetAllCountriesQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Page is < 1 or > 100_000)
            errors["page"] = ["Page must be between 1 and 100000."];

        if (query.PageSize is < 1 or > 100)
            errors["pageSize"] = ["Page size must be between 1 and 100."];

        if (query.Search?.Trim().Length > 100)
            errors["search"] = ["Search must be 100 characters or fewer."];

        if (query.SortBy?.Trim().ToLowerInvariant()
            is not ("name" or "code" or "createdatutc"))
        {
            errors["sortBy"] = ["Use name, code, or createdAtUtc."];
        }

        if (query.SortDirection?.Trim().ToLowerInvariant()
            is not ("asc" or "desc"))
        {
            errors["sortDirection"] = ["Use asc or desc."];
        }

        return errors;
    }
}