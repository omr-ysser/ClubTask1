using ClubTask.Domain.Enums;

namespace ClubTask.Application.Features.Documents.Queries.GetDocumentContent;

public sealed record GetDocumentContentResponse(
    byte[] Content,
    string ContentType,
    DocumentFileType FileType);