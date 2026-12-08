namespace ClubTask.Domain.Entities.Common;

public abstract class AuditableEntity
{
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? CreatedByAccountId { get; set; }

    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public Guid? UpdatedByAccountId { get; set; }

    public DateTimeOffset? DeletedAtUtc { get; set; }
    public Guid? DeletedByAccountId { get; set; }
}