using Captcha.Application.Options;
using Captcha.DataAccess.Dtos.Requests;
using Captcha.DataAccess.Dtos.Responses;
using Microsoft.Extensions.Caching.Memory;

namespace Captcha.Application.Services;

public interface ICaptchaService
{
    CaptchaResponse Generate();
    CaptchaValidationResponse Validate(CaptchaValidationRequest request);
}

public class CaptchaService(CaptchaOptions options, IMemoryCache cache) : ICaptchaService
{
    private readonly CaptchaOptions _options = options;
    private readonly IMemoryCache _cache = cache;
    private readonly Random _random;


    #region generate
    public CaptchaResponse Generate()
    {
        // Generate random captcha text
        var captchaText = GenerateRandomText();

        // Create unique ID for this challenge
        var captchaId = Guid.NewGuid().ToString();

        // Store the captcha answer in cache
        var expiresAt = DateTime.Now.AddMinutes(_options.ExpirationMinutes);
        _cache.Set(captchaId, captchaText, expiresAt);

        return new CaptchaResponse
        {
            Id = captchaId,
            Code = captchaText,
            ExpiresAt = expiresAt
        };
    }

    private string GenerateRandomText()
    {
        var chars = new char[_options.TextLength];
        for (int i = 0; i < _options.TextLength; i++)
        {
            chars[i] = _options.AllowedCharacters[_random.Next(_options.AllowedCharacters.Length)];
        }
        return new string(chars);
    }
    #endregion

    #region valdiate
    public CaptchaValidationResponse Validate(CaptchaValidationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CaptchaId))
        {
            return CaptchaValidationResponse.Failure("Captcha ID is required");
        }

        if (string.IsNullOrWhiteSpace(request.Answer))
        {
            return CaptchaValidationResponse.Failure("Answer is required");
        }

        // Try to get the stored captcha text
        if (!_cache.TryGetValue(request.CaptchaId, out string? storedText))
        {
            return CaptchaValidationResponse.Failure("Captcha has expired or does not exist");
        }

        // Remove from cache (captcha can only be validated once)
        _cache.Remove(request.CaptchaId);

        // Compare case-insensitively
        var isValid = string.Equals(storedText, request.Answer, StringComparison.OrdinalIgnoreCase);

        return isValid
            ? CaptchaValidationResponse.Success()
            : CaptchaValidationResponse.Failure("Incorrect answer");
    }
    #endregion
}