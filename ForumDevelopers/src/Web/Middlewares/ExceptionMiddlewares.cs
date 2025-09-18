using System.Text.Json;
using Application.Exceptions;
using Shared;

namespace Web.Middlewares;

public class ExceptionMiddlewares
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddlewares> _logger;

    public ExceptionMiddlewares(RequestDelegate next, ILogger<ExceptionMiddlewares> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, exception.Message);

        (int code, Error[]? errors) = exception switch
        {
            BadRequestException badRequestException => (StatusCodes.Status500InternalServerError,
                JsonSerializer.Deserialize<Error[]>(exception.Message)),

            NotFoundException notFoundException => (StatusCodes.Status404NotFound,
                JsonSerializer.Deserialize<Error[]>(exception.Message)),

            _ => (StatusCodes.Status500InternalServerError, [Error.Failure(null, "Something went wrong.")])
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = code;

        await context.Response.WriteAsJsonAsync(errors);
    }
}

public static class ExceptionMiddlewareExtension
{
    public static IApplicationBuilder UseExceptionMiddleware(this WebApplication app) =>
        app.UseMiddleware<ExceptionMiddlewares>();
}
