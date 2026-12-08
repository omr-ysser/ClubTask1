namespace ClubTask.Application.Features.Documents.Queries.GetDocumentContent;

public sealed class GetDocumentContentValidator
{
    public Dictionary<string, string[]> Validate(GetDocumentContentQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id == Guid.Empty)
        {
            errors["id"] = ["Enter a non-empty document ID."];
        }

        return errors;
    }
}