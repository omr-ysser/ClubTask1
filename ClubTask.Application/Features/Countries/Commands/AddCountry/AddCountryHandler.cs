using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using ClubTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Countries.Commands.AddCountry;

public sealed class AddCountryHandler(
    IAppDbContext db,
    AddCountryValidator validator)
{
    public async Task<Result<AddCountryResponse>> HandleAsync(
        AddCountryCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(command);

        if (errors.Count > 0)
            return Result<AddCountryResponse>.Failure(Error.Validation(errors));

        var code = command.Code!.Trim().ToUpperInvariant();

        var countriesWithCode = db.Countries
            .IgnoreQueryFilters()
            .Where(country => country.Code == code);

        if (await countriesWithCode.AnyAsync(cancellationToken))
            return DuplicateCode();

        var country = new Country
        {
            Name = command.Name!.Trim(),
            Code = code
        };

        db.Countries.Add(country);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            if (await countriesWithCode.AnyAsync(cancellationToken))
                return DuplicateCode();

            throw;
        }

        return Result<AddCountryResponse>.Success(new AddCountryResponse(
            country.Id,
            country.Name,
            country.Code,
            country.CreatedAtUtc,
            country.CreatedByAccountId));
    }

    private static Result<AddCountryResponse> DuplicateCode() =>
        Result<AddCountryResponse>.Failure(Error.Conflict(
            "countries.code_already_exists",
            "This country code is already in use."));
}