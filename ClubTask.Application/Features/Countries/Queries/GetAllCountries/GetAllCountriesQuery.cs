namespace ClubTask.Application.Features.Countries.Queries.GetAllCountries;

public sealed class GetAllCountriesQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public string SortBy { get; set; } = "name";
    public string SortDirection { get; set; } = "asc";
}