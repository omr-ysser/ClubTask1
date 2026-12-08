using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Cities.Commands.AddCity;

public sealed class AddCityHandler(
    IAppDbContext db,
    AddCityValidator validator)
{
    public async Task<Result<AddCityResponse>> HandleAsync(
        AddCityCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(command);

        if (errors.Count > 0)
            return Result<AddCityResponse>.Failure(Error.Validation(errors));

        var country = await db.Countries
            .AsNoTracking()
            .Where(item => item.Id == command.CountryId!.Value)
            .Select(item => new { item.Id, item.Name, item.Code })
            .SingleOrDefaultAsync(cancellationToken);

        if (country is null)
        {
            return Result<AddCityResponse>.Failure(Error.Validation(
                "countryId", "The selected country does not exist."));
        }

        var city = new City
        {
            Name = command.Name!.Trim(),
            CountryId = country.Id
        };

        db.Cities.Add(city);
        await db.SaveChangesAsync(cancellationToken);

        return Result<AddCityResponse>.Success(new AddCityResponse(
            city.Id,
            city.Name,
            city.CountryId,
            country.Name,
            country.Code,
            city.CreatedAtUtc,
            city.CreatedByAccountId));
    }
}