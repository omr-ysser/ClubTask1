using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Commands.DeleteClub;

public sealed class DeleteClubHandler(
    IAppDbContext db,
    DeleteClubValidator validator)
{
    public async Task<Result<Unit>> HandleAsync(
        DeleteClubCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(command);

        if (errors.Count > 0)
            return Result<Unit>.Failure(Error.Validation(errors));

        var club = await db.Clubs.SingleOrDefaultAsync(
            item => item.Id == command.Id, cancellationToken);

        if (club is null)
        {
            return Result<Unit>.Failure(
                Error.NotFound("clubs.not_found", "Club not found."));
        }

        db.Clubs.Remove(club);
        await db.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}