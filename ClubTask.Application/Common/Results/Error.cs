namespace ClubTask.Application.Common.Results;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict
}

public sealed class Error
{
    private Error(
        ErrorType type,
        string code,
        string message,
        Dictionary<string, string[]>? errors = null)
    {
        Type = type;
        Code = code;
        Message = message;
        Errors = errors;
    }

    public ErrorType Type { get; }
    public string Code { get; }
    public string Message { get; }
    public Dictionary<string, string[]>? Errors { get; }

    public static Error Validation(Dictionary<string, string[]> errors) =>
        new(
            ErrorType.Validation,
            "validation.failed",
            "One or more validation errors occurred.",
            errors);

    public static Error Validation(string field, string message) =>
        Validation(new Dictionary<string, string[]>
        {
            [field] = [message]
        });

    public static Error NotFound(string code, string message) =>
        new(ErrorType.NotFound, code, message);

    public static Error Conflict(string code, string message) =>
        new(ErrorType.Conflict, code, message);
}