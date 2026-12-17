namespace SharedKernel.Common;

public sealed class ApiResponse<T>
{
    public T? Data { get; set; }
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }

    public static ApiResponse<T> Fail(string errorMessage, string? errorCode = null)
    {
        return new ApiResponse<T>
        {
            Succeeded = false,
            Message = errorMessage,
            ErrorCode = errorCode
        };
    }

    public static ApiResponse<T> Success(T data, string? message = null)
    {
        return new ApiResponse<T>
        {
            Succeeded = true,
            Data = data,
            Message = message ?? "Success"
        };
    }
}