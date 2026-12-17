namespace SharedKernel.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(string resourceName, string identifier)
        : base($"{resourceName} with identifier '{identifier}' was not found")
    {
    }

    public NotFoundException(string message) : base(message)
    {
    }
}