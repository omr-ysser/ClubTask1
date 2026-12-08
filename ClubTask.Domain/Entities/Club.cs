using ClubTask.Domain.Entities.Common;

namespace ClubTask.Domain.Entities;

public sealed class Club : AuditableEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string LocationUrl { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public bool ShowInPoloCamps { get; set; }

    public int? CityId { get; set; }
    public City? City { get; set; }

    public Guid? ImageDocumentId { get; set; }
    public Document? Image { get; set; }

    public bool IsDeleted { get; set; }
}