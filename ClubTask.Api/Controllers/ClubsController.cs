using ClubTask.Api.Extensions;
using ClubTask.Application.Features.Clubs.Commands.CreateClub;
using ClubTask.Application.Features.Clubs.Commands.DeleteClub;
using ClubTask.Application.Features.Clubs.Commands.RestoreClub;
using ClubTask.Application.Features.Clubs.Commands.UpdateClub;
using ClubTask.Application.Features.Clubs.Commands.UpdateShowInPoloCamps;
using ClubTask.Application.Features.Clubs.Queries.GetAllClubs;
using ClubTask.Application.Features.Clubs.Queries.GetClubById;
using Microsoft.AspNetCore.Mvc;

namespace ClubTask.Api.Controllers;

[ApiController]
[Route("api/admin/clubs")]
public sealed class ClubsController : ControllerBase
{
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(CreateClubResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Create(
        [FromBody] CreateClubCommand command,
        [FromServices] CreateClubHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);

        return result.ToActionResult(club => CreatedAtAction(
            nameof(GetById), new { id = club.Id }, club));
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetAllClubsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAll(
        [FromQuery] GetAllClubsQuery query,
        [FromServices] GetAllClubsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(query, cancellationToken);

        return result.ToActionResult(clubs => Ok(clubs));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetClubByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(
        Guid id,
        [FromServices] GetClubByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetClubByIdQuery(id), cancellationToken);

        return result.ToActionResult(club => Ok(club));
    }

    [HttpPut("{id:guid}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(UpdateClubResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Update(
        Guid id,
        [FromBody] UpdateClubCommand command,
        [FromServices] UpdateClubHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, command, cancellationToken);

        return result.ToActionResult(club => Ok(club));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(
        Guid id,
        [FromServices] DeleteClubHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new DeleteClubCommand(id), cancellationToken);

        return result.ToActionResult(_ => NoContent());
    }

    [HttpPatch("{id:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Restore(
        Guid id,
        [FromServices] RestoreClubHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new RestoreClubCommand(id), cancellationToken);

        return result.ToActionResult(_ => NoContent());
    }

    [HttpPatch("{id:guid}/polo-camps")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateShowInPoloCamps(
        Guid id,
        [FromBody] UpdateShowInPoloCampsCommand command,
        [FromServices] UpdateShowInPoloCampsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, command, cancellationToken);

        return result.ToActionResult(_ => NoContent());
    }
}