using System.Text.Json;
using MusicStream.Api.Exceptions;

namespace MusicStream.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (ExternalApiException ex)
        {
            _logger.LogWarning(ex, "Сбой внешнего каталога Jamendo");
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = string.IsNullOrWhiteSpace(ex.Message)
                    ? "Внешний каталог временно недоступен"
                    : ex.Message
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Непредвиденная ошибка сервера");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = "Внутренняя ошибка сервера"
            }));
        }
    }
}
