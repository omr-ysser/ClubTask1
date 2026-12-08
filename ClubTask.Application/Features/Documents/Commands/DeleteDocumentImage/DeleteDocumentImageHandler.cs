using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Documents.Commands.DeleteDocumentImage;

public sealed class DeleteDocumentImageHandler(IAppDbContext db)
{
    public async Task<Result<Unit>> HandleAsync(
        DeleteDocumentImageCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Id == Guid.Empty)
        {
            return Result<Unit>.Failure(
                Error.Validation("id", "Enter a non-empty document ID."));
        }

        var document = await db.Documents.SingleOrDefaultAsync(
            item => item.Id == command.Id, cancellationToken);

        if (document is null)
        {
            return Result<Unit>.Failure(
                Error.NotFound("documents.not_found", "Document not found."));
        }

        if (document.FileType is not (
            DocumentFileType.Png or
            DocumentFileType.Jpeg or
            DocumentFileType.Webp))
        {
            return Result<Unit>.Failure(Error.Validation(
                "id", "This action deletes PNG, JPEG, and WEBP images only."));
        }

        var linkedToClub = await db.Clubs.AnyAsync(
            club => club.ImageDocumentId == document.Id,
            cancellationToken);

        if (linkedToClub)
        {
            return Result<Unit>.Failure(Error.Conflict(
                "documents.linked_to_club",
                "Unlink or replace the club image before deleting it."));
        }

        db.Documents.Remove(document);
        await db.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}