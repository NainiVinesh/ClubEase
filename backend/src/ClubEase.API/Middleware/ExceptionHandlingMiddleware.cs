using System.Text.Json;
using ClubEase.Application.Common.Exceptions;
using ClubEase.Application.Common.Models;

namespace ClubEase.API.Middleware;

/// <summary>Translates unhandled/application exceptions into the standard API response envelope.</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, message, errors) = exception switch
        {
            ValidationException v => (StatusCodes.Status400BadRequest, v.Message,
                v.Errors.SelectMany(e => e.Value.Select(m => $"{e.Key}: {m}"))),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message, null),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message, null),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message, null),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, exception.Message, null),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", (IEnumerable<string>?)null)
        };

        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Unhandled exception processing {Path}", context.Request.Path);
        else
            _logger.LogWarning("Handled {Type}: {Message}", exception.GetType().Name, exception.Message);

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        var payload = ApiResponse.Fail(message, errors);
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
