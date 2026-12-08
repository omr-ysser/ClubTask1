namespace ClubTask.Application.Features.Documents.Queries.GetAllDocuments;

public sealed class GetAllDocumentsValidator
{
    public Dictionary<string, string[]> Validate(GetAllDocumentsQuery query)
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

        return errors;
    }
}