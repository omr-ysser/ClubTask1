using ClubTask.Api.Extensions;
using ClubTask.Application.Features.Countries.Commands.AddCountry;
using ClubTask.Application.Features.Countries.Queries.GetAllCountries;
using ClubTask.Application.Features.Countries.Queries.GetCountryById;
using Microsoft.AspNetCore.Mvc;

namespace ClubTask.Api.Controllers;

[ApiController]
[Route("api/admin/countries")]
public sealed class CountriesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(AddCountryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Add(
        [FromBody] AddCountryCommand command,
        [FromServices] AddCountryHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(command, cancellationToken);

        return result.ToActionResult(country => CreatedAtAction(
            nameof(GetById), new { id = country.Id }, country));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GetCountryByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(
        int id,
        [FromServices] GetCountryByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetCountryByIdQuery(id), cancellationToken);

        return result.ToActionResult(country => Ok(country));
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetAllCountriesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAll(
        [FromQuery] GetAllCountriesQuery query,
        [FromServices] GetAllCountriesHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(query, cancellationToken);

        return result.ToActionResult(countries => Ok(countries));
    }
}