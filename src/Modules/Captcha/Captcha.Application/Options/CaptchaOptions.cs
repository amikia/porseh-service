namespace Captcha.Application.Options;

/// <summary>
/// Configuration options for captcha generation
/// </summary>
public sealed class CaptchaOptions
{
    /// <summary>
    /// Length of the captcha text
    /// </summary>
    public int TextLength { get; set; } = 6;

    /// <summary>
    /// Image width in pixels
    /// </summary>
    public int Width { get; set; } = 200;

    /// <summary>
    /// Image height in pixels
    /// </summary>
    public int Height { get; set; } = 70;

    /// <summary>
    /// How long the captcha is valid (in minutes)
    /// </summary>
    public int ExpirationMinutes { get; set; } = 5;

    /// <summary>
    /// Characters allowed in captcha text (excludes ambiguous characters like 0/O, 1/I)
    /// </summary>
    public string AllowedCharacters { get; set; } = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <summary>
    /// Font size for the captcha text
    /// </summary>
    public int FontSize { get; set; } = 32;
}