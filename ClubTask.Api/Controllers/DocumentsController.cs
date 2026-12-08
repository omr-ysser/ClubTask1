using ClubTask.Api.Extensions;
using ClubTask.Application.Common.Results;
using ClubTask.Application.Features.Documents.Commands.CreateDocument;
using ClubTask.Application.Features.Documents.Commands.DeleteDocumentImage;
using ClubTask.Application.Features.Documents.Queries.GetAllDocuments;
using ClubTask.Application.Features.Documents.Queries.GetDocumentContent;
using ClubTask.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ClubTask.Api.Controllers;

[ApiController]
[Route("api/admin/documents")]
public sealed class DocumentsController : ControllerBase
{
    private const int MaxRequestBytes = 6 * 1024 * 1024;

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    [ProducesResponseType(typeof(CreateDocumentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult> Create(
        IFormFile? file,
        [FromServices] CreateDocumentHandler handler,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return Error.Validation("file", "Upload a file.").ToActionResult();

        if (file.Length > CreateDocumentValidator.MaxFileBytes)
        {
            return Error.Validation(
                "file", "The file must be 5 MB or smaller.").ToActionResult();
        }

        using var buffer = new MemoryStream((int)file.Length);
        await file.CopyToAsync(buffer, cancellationToken);

        var result = await handler.HandleAsync(
            new CreateDocumentCommand(buffer.ToArray()), cancellationToken);

        return result.ToActionResult(document => CreatedAtAction(
            nameof(GetContent), new { id = document.Id }, document));
    }

    [HttpGet]
    [ProducesResponseType(typeof(GetAllDocumentsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAll(
        [FromServices] GetAllDocumentsHandler handler,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await handler.HandleAsync(
            new GetAllDocumentsQuery(page, pageSize), cancellationToken);

        return result.ToActionResult(documents => Ok(documents));
    }

    [HttpGet("{id:guid}/content")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetContent(
        Guid id,
        [FromServices] GetDocumentContentHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new GetDocumentContentQuery(id), cancellationToken);

        return result.ToActionResult(document =>
        {
            Response.Headers["X-Content-Type-Options"] = "nosniff";

            return document.FileType == DocumentFileType.Pdf
                ? File(document.Content, document.ContentType, $"document-{id:N}.pdf")
                : File(document.Content, document.ContentType);
        });
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> DeleteImage(
        Guid id,
        [FromServices] DeleteDocumentImageHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            new DeleteDocumentImageCommand(id), cancellationToken);

        return result.ToActionResult(_ => NoContent());
    }
}