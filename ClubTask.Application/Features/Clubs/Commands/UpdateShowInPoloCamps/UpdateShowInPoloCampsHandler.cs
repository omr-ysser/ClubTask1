using ClubTask.Application.Abstractions.Persistence;
using ClubTask.Application.Common.Results;
using Microsoft.EntityFrameworkCore;

namespace ClubTask.Application.Features.Clubs.Commands.UpdateShowInPoloCamps;

public sealed class UpdateShowInPoloCampsHandler(
    IAppDbContext db,
    UpdateShowInPoloCampsValidator validator)
{
    public async Task<Result<Unit>> HandleAsync(
        Guid id,
        UpdateShowInPoloCampsCommand command,
        CancellationToken cancellationToken)
    {
        var errors = validator.Validate(id, command);

        if (errors.Count > 0)
            return Result<Unit>.Failure(Error.Validation(errors));

        var club = await db.Clubs.SingleOrDefaultAsync(
            item => item.Id == id, cancellationToken);

        if (club is null)
        {
            return Result<Unit>.Failure(
                Error.NotFound("clubs.not_found", "Club not found."));
        }

        var showInPoloCamps = command.ShowInPoloCamps!.Value;

        if (club.ShowInPoloCamps != showInPoloCamps)
        {
            club.ShowInPoloCamps = showInPoloCamps;
            await db.SaveChangesAsync(cancellationToken);
        }

        return Result<Unit>.Success(Unit.Value);
    }
}