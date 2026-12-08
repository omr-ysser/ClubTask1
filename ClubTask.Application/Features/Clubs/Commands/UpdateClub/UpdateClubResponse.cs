namespace ClubTask.Application.Features.Clubs.Commands.UpdateClub;

public sealed record UpdateClubResponse(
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
    Guid ImageDocumentId,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId,
    DateTimeOffset? UpdatedAtUtc,
    Guid? UpdatedByAccountId);