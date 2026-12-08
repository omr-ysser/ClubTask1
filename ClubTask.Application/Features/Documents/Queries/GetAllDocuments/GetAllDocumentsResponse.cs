using ClubTask.Domain.Enums;

namespace ClubTask.Application.Features.Documents.Queries.GetAllDocuments;

public sealed record DocumentListItemDto(
    Guid Id,
    DocumentFileType FileType,
    string ContentType,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId,
    DateTimeOffset? UpdatedAtUtc,
    Guid? UpdatedByAccountId);

public sealed record GetAllDocumentsResponse(
    IReadOnlyList<DocumentListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount);