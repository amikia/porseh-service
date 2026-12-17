using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SharedKernel.Exceptions;
using System.Net;
using System.Text.Json;

namespace SharedKernel.Middlewares;

public sealed class ErrorHandlerMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlerMiddleware> _logger;

    public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        var apiResponse = new { succeeded = false, message = "", errorCode = "", timestamp = DateTime.Now };

        switch (exception)
        {
            case ValidationException ve:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                apiResponse = new { succeeded = false, message = "Validation failed", errorCode = "VALIDATION_ERROR", timestamp = DateTime.Now };
                break;

            case NotFoundException nfe:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                apiResponse = new { succeeded = false, message = nfe.Message, errorCode = "NOT_FOUND", timestamp = DateTime.Now };
                break;

            case AppException ae:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                apiResponse = new { succeeded = false, message = ae.Message, errorCode = ae.ErrorCode ?? "APPLICATION_ERROR", timestamp = DateTime.Now };
                break;

            case UnauthorizedException ue:
                response.StatusCode = (int)HttpStatusCode.Unauthorized;
                apiResponse = new { succeeded = false, message = ue.Message, errorCode = "UNAUTHORIZED", timestamp = DateTime.Now };
                break;

            case ForbiddenException fe:
                response.StatusCode = (int)HttpStatusCode.Forbidden;
                apiResponse = new { succeeded = false, message = fe.Message, errorCode = "FORBIDDEN", timestamp = DateTime.Now };
                break;

            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                apiResponse = new { succeeded = false, message = "Internal Server Error", errorCode = "INTERNAL_ERROR", timestamp = DateTime.Now };
                break;
        }

        var result = JsonSerializer.Serialize(apiResponse, SerializerOptions);

        return response.WriteAsync(result);
    }
}