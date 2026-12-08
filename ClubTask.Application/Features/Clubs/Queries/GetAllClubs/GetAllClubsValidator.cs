namespace ClubTask.Application.Features.Clubs.Queries.GetAllClubs;

public sealed class GetAllClubsValidator
{
    private static readonly HashSet<string> AllowedSortFields =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "name",
            "city",
            "country",
            "createdAtUtc",
            "updatedAtUtc"
        };

    public Dictionary<string, string[]> Validate(GetAllClubsQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Page is < 1 or > 100_000)
        {
            errors["page"] = ["Page must be between 1 and 100000."];
        }

        if (query.PageSize is < 1 or > 100)
        {
            errors["pageSize"] = ["Page size must be between 1 and 100."];
        }

        if (query.Search?.Trim().Length > 100)
        {
            errors["search"] = ["Search must be 100 characters or fewer."];
        }

        if (query.CountryId is <= 0)
        {
            errors["countryId"] = ["Enter a positive country ID."];
        }

        if (query.CityId is <= 0)
        {
            errors["cityId"] = ["Enter a positive city ID."];
        }

        if (query.CreatedFromUtc is { } from &&
            query.CreatedToUtc is { } to &&
            from > to)
        {
            errors["createdToUtc"] =
                ["The end date must be on or after the start date."];
        }

        if (string.IsNullOrWhiteSpace(query.SortBy) ||
            !AllowedSortFields.Contains(query.SortBy.Trim()))
        {
            errors["sortBy"] =
                ["Use name, city, country, createdAtUtc, or updatedAtUtc."];
        }

        var direction = query.SortDirection?.Trim();

        if (!string.Equals(direction, "asc", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase))
        {
            errors["sortDirection"] = ["Use asc or desc."];
        }

        return errors;
    }
}