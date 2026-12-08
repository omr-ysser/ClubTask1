using ClubTask.Application.Features.Clubs.Queries.GetClubById;

namespace ClubTask.Application.Features.Clubs.Queries.GetAllClubs;

public sealed record ClubListItemDto(
    Guid Id,
    string Name,
    string LocationUrl,
    string? ContactNumber,
    bool ShowInPoloCamps,
    ClubCityDto? City,
    ClubCountryDto? Country,
    ClubImageDto? Image,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);

public sealed record GetAllClubsResponse(
    IReadOnlyList<ClubListItemDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);