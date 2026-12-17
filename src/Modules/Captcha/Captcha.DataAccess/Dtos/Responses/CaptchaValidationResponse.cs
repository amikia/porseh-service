namespace Captcha.DataAccess.Dtos.Responses;

/// <summary>
/// Result of captcha validation
/// </summary>
public sealed class CaptchaValidationResponse
{
    /// <summary>
    /// Whether the captcha was valid
    /// </summary>
    public required bool IsValid { get; init; }

    /// <summary>
    /// Error message if validation failed
    /// </summary>
    public string? ErrorMessage { get; init; }

    public static CaptchaValidationResponse Success() => new() { IsValid = true };

    public static CaptchaValidationResponse Failure(string errorMessage) => new()
    {
        IsValid = false,
        ErrorMessage = errorMessage
    };
}