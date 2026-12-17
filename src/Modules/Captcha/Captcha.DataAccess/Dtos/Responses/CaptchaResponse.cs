namespace Captcha.DataAccess.Dtos.Responses;

/// <summary>
/// Response model for captcha generation
/// </summary>
public sealed class CaptchaResponse
{
    /// <summary>
    /// Unique identifier for this captcha challenge
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Base64-encoded image with data URI scheme (data:image/png;base64,...)
    /// </summary>
    public required string Code { get; init; }

    /// <summary>
    /// Expiration timestamp
    /// </summary>
    public required DateTime ExpiresAt { get; init; }
}