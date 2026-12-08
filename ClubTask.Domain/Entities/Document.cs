using ClubTask.Domain.Entities.Common;
using ClubTask.Domain.Enums;

namespace ClubTask.Domain.Entities;

public sealed class Document : AuditableEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DocumentFileType FileType { get; set; }

    public string ContentType { get; set; } = string.Empty;
    public byte[] Content { get; set; } = [];

    public bool IsDeleted { get; set; }
}