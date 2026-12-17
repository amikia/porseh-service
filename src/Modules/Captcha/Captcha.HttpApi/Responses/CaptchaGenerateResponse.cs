namespace Captcha.HttpApi.Responses;

public sealed class CaptchaGenerateResponse
{
    public required string Id { get; init; }
    public required DateTime ExpiresAt { get; init; }
}