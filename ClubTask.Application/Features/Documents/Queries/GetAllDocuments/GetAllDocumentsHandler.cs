using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Documents.Queries.GetAllDocuments;

public sealed class GetAllDocumentsHandler(
    IAppDbContext db,
    GetAllDocumentsValidator validator)
{
    public async Task<Result<GetAllDocumentsResponse>> HandleAsync(
        GetAllDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
            return Result<GetAllDocumentsResponse>.Failure(Error.Validation(errors));

        var documents = db.Documents.AsNoTracking();
        var totalCount = await documents.CountAsync(cancellationToken);

        var items = await documents
            .OrderByDescending(document => document.CreatedAtUtc)
            .ThenBy(document => document.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(document => new DocumentListItemDto(
                document.Id,
                document.FileType,
                document.ContentType,
                document.CreatedAtUtc,
                document.CreatedByAccountId,
                document.UpdatedAtUtc,
                document.UpdatedByAccountId))
            .ToListAsync(cancellationToken);

        return Result<GetAllDocumentsResponse>.Success(
            new GetAllDocumentsResponse(
                items, query.Page, query.PageSize, totalCount));
    }
}