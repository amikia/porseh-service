namespace SharedKernel.Exceptions;

public sealed class ApplicationException : Exception
{
    public string? ErrorCode { get; }

    public ApplicationException(string message, string? errorCode = null)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public ApplicationException(string message, Exception innerException, string? errorCode = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}