using ClubTask.Domain.Entities.Common;

namespace ClubTask.Domain.Entities;

public sealed class City : AuditableEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public ICollection<Club> Clubs { get; } = new List<Club>();

    public bool IsDeleted { get; set; }
}