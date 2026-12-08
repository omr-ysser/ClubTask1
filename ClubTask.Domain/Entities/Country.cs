using ClubTask.Domain.Entities.Common;

namespace ClubTask.Domain.Entities;

public sealed class Country : AuditableEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public ICollection<City> Cities { get; } = new List<City>();

    public bool IsDeleted { get; set; }
}