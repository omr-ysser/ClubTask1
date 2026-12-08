using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Documents.Queries.GetDocumentContent;

public sealed class GetDocumentContentHandler(
    IAppDbContext db,
    GetDocumentContentValidator validator)
{
    public async Task<Result<GetDocumentContentResponse>> HandleAsync(
        GetDocumentContentQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
        {
            return Result<GetDocumentContentResponse>.Failure(
                Error.Validation(errors));
        }

        var document = await db.Documents
            .AsNoTracking()
            .Where(item => item.Id == query.Id)
            .Select(item => new GetDocumentContentResponse(
                item.Content, item.ContentType, item.FileType))
            .SingleOrDefaultAsync(cancellationToken);

        return document is null
            ? Result<GetDocumentContentResponse>.Failure(
                Error.NotFound("documents.not_found", "Document not found."))
            : Result<GetDocumentContentResponse>.Success(document);
    }
}