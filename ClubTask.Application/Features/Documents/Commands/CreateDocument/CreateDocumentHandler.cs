using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubDocument = ClubTask.Domain.Entities.Document;

namespace ClubTask.Application.Features.Documents.Commands.CreateDocument;

public sealed class CreateDocumentHandler(
    IAppDbContext db,
    CreateDocumentValidator validator)
{
    public async Task<Result<CreateDocumentResponse>> HandleAsync(
        CreateDocumentCommand command,
        CancellationToken cancellationToken)
    {
        var error = validator.Validate(
            command, out var fileType, out var contentType);

        if (error is not null)
        {
            return Result<CreateDocumentResponse>.Failure(
                Error.Validation("file", error));
        }

        var document = new ClubDocument
        {
            FileType = fileType!.Value,
            ContentType = contentType!,
            Content = command.Content!
        };

        db.Documents.Add(document);
        await db.SaveChangesAsync(cancellationToken);

        return Result<CreateDocumentResponse>.Success(new CreateDocumentResponse(
            document.Id,
            document.FileType,
            document.ContentType,
            document.Content.Length,
            document.CreatedAtUtc,
            document.CreatedByAccountId));
    }
}