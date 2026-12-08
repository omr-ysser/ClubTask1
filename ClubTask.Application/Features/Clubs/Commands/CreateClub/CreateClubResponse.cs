namespace ClubTask.Application.Features.Clubs.Commands.CreateClub;

public sealed record CreateClubResponse(
    Guid Id,
    string Name,
    string LocationUrl,
    string? ContactNumber,
    bool ShowInPoloCamps,
    int CountryId,
    string CountryName,
    string CountryCode,
    int CityId,
    string CityName,
    Guid? ImageDocumentId,
    bool IsDeleted,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId);