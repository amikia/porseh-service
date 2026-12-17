namespace Captcha.DataAccess.Dtos.Requests;

/// <summary>
/// Request model for captcha validation
/// </summary>
public class CaptchaValidationRequest
{
    /// <summary>
    /// Captcha challenge identifier
    /// </summary>
    public required string CaptchaId { get; init; }

    /// <summary>
    /// User's answer to the captcha challenge
    /// </summary>
    public required string Answer { get; init; }
}