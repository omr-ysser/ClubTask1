namespace ClubTask.Application.Features.Clubs.Queries.GetAllClubs;

public sealed class GetAllClubsQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }

    public int? CountryId { get; set; }
    public int? CityId { get; set; }
    public bool? ShowInPoloCamps { get; set; }
    public bool? HasImage { get; set; }

    public DateTimeOffset? CreatedFromUtc { get; set; }
    public DateTimeOffset? CreatedToUtc { get; set; }

    public string SortBy { get; set; } = "createdAtUtc";
    public string SortDirection { get; set; } = "desc";
}