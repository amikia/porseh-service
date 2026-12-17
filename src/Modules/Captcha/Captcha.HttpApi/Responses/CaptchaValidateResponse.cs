namespace Captcha.HttpApi.Responses;

public sealed class CaptchaValidateResponse
{
    public required bool IsValid { get; init; }
    public string? ErrorMessage { get; init; }
}