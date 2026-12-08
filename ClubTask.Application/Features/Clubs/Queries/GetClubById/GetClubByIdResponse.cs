using ClubTask.Domain.Enums;

namespace ClubTask.Application.Features.Clubs.Queries.GetClubById;

public sealed record GetClubByIdResponse(
    Guid Id,
    string Name,
    string LocationUrl,
    string? ContactNumber,
    bool ShowInPoloCamps,
    ClubCityDto? City,
    ClubCountryDto? Country,
    ClubImageDto? Image,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId,
    DateTimeOffset? UpdatedAtUtc,
    Guid? UpdatedByAccountId);

public sealed record ClubCityDto(
    int Id,
    string Name);

public sealed record ClubCountryDto(
    int Id,
    string Name,
    string Code);

public sealed record ClubImageDto(
    Guid DocumentId,
    DocumentFileType FileType,
    string ContentType);