using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Cities.Queries.GetCityById;

public sealed class GetCityByIdHandler(
    IAppDbContext db,
    GetCityByIdValidator validator)
{
    public async Task<Result<GetCityByIdResponse>> HandleAsync(
        GetCityByIdQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
            return Result<GetCityByIdResponse>.Failure(Error.Validation(errors));

        var city = await db.Cities
            .AsNoTracking()
            .Where(item => item.Id == query.Id)
            .Select(item => new GetCityByIdResponse(
                item.Id,
                item.Name,
                item.CountryId,
                item.Country.Name,
                item.Country.Code,
                item.CreatedAtUtc,
                item.CreatedByAccountId,
                item.UpdatedAtUtc,
                item.UpdatedByAccountId))
            .SingleOrDefaultAsync(cancellationToken);

        return city is null
            ? Result<GetCityByIdResponse>.Failure(
                Error.NotFound("cities.not_found", "City not found."))
            : Result<GetCityByIdResponse>.Success(city);
    }
}