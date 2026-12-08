using ClubTask.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace ClubTask.Api.Extensions;

public static class ResultExtensions
{
    public static ActionResult ToActionResult<T>(
        this Result<T> result,
        Func<T, ActionResult> onSuccess)
    {
        return result.IsSuccess
            ? onSuccess(result.Value)
            : result.Error!.ToActionResult();
    }

    public static ActionResult ToActionResult(this Error error)
    {
        ProblemDetails problem;

        switch (error.Type)
        {
            case ErrorType.Validation:
                problem = new ValidationProblemDetails(error.Errors!)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = error.Message
                };
                break;

            case ErrorType.NotFound:
                problem = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Not Found",
                    Detail = error.Message
                };
                break;

            case ErrorType.Conflict:
                problem = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Conflict",
                    Detail = error.Message
                };
                break;

            default:
                throw new InvalidOperationException(
                    $"No HTTP status is configured for {error.Type}.");
        }

        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = problem.Status,
            ContentTypes = { "application/problem+json" }
        };
    }
}