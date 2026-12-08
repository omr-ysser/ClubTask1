using ClubTask.Domain.Enums;

namespace ClubTask.Application.Features.Documents.Commands.CreateDocument;

public sealed record CreateDocumentResponse(
    Guid Id,
    DocumentFileType FileType,
    string ContentType,
    int SizeInBytes,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId);