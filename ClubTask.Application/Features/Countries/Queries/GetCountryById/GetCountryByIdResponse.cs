namespace ClubTask.Application.Features.Countries.Queries.GetCountryById;

public sealed record GetCountryByIdResponse(
    int Id,
    string Name,
    string Code,
    DateTimeOffset CreatedAtUtc,
    Guid? CreatedByAccountId,
    DateTimeOffset? UpdatedAtUtc,
    Guid? UpdatedByAccountId);