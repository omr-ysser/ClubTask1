using ClubTask.Api.Extensions;
using ClubTask.Application.Features.Cities.Commands.AddCity;
using ClubTask.Application.Features.Cities.Queries.GetCitiesByCountryId;
using ClubTask.Application.Features.Cities.Queries.GetCityById;
using Microsoft.AspNetCore.Mvc;

namespace ClubTask.Api.Controllers;

[ApiController]
[Route("api/admin/cities")]
public sealed class CitiesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(AddCityResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Add(
        [FromBody] AddCityCommand command,
        [FromServices] AddCityHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);

        return result.ToActionResult(city => CreatedAtAction(
            nameof(GetById), new { id = city.Id }, city));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GetCityByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(
        int id,
        [FromServices] GetCityByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetCityByIdQuery(id), cancellationToken);

        return result.ToActionResult(city => Ok(city));
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetCitiesByCountryIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetByCountryId(
        [FromQuery] int countryId,
        [FromServices] GetCitiesByCountryIdHandler handler,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null)
    {
        var query = new GetCitiesByCountryIdQuery(
            countryId, page, pageSize, search);

        var result = await handler.HandleAsync(query, cancellationToken);

        return result.ToActionResult(response => Ok(response));
    }
}