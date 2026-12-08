using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Countries.Queries.GetCountryById;

public sealed class GetCountryByIdHandler(
    IAppDbContext db,
    GetCountryByIdValidator validator)
{
    public async Task<Result<GetCountryByIdResponse>> HandleAsync(
        GetCountryByIdQuery query,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(query);

        if (errors.Count > 0)
            return Result<GetCountryByIdResponse>.Failure(Error.Validation(errors));

        var country = await db.Countries
            .AsNoTracking()
            .Where(item => item.Id == query.Id)
            .Select(item => new GetCountryByIdResponse(
                item.Id,
                item.Name,
                item.Code,
                item.CreatedAtUtc,
                item.CreatedByAccountId,
                item.UpdatedAtUtc,
                item.UpdatedByAccountId))
            .SingleOrDefaultAsync(cancellationToken);

        return country is null
            ? Result<GetCountryByIdResponse>.Failure(
                Error.NotFound("countries.not_found", "Country not found."))
            : Result<GetCountryByIdResponse>.Success(country);
    }
}