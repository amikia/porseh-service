namespace SharedKernel.Exceptions;

public sealed class ValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(string fieldName, string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]> { { fieldName, new[] { message } } };
    }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("Validation failed")
    {
        Errors = errors;
    }
}