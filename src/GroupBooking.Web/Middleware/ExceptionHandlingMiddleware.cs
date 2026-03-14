using System.Net;
using System.Text.Json;
using FluentValidation;

namespace GroupBooking.Web.Middleware;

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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                new
                {
                    error = "Validation failed",
                    details = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
                } as object),

            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                new { error = exception.Message } as object),

            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                new { error = exception.Message } as object),

            _ => (
                HttpStatusCode.InternalServerError,
                new { error = "An unexpected error occurred." } as object)
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(message, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
