using Microsoft.Data.SqlClient;
using System.Net;
using System.Text.Json;

namespace CineReserve.Api.Middleware;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, exception.Message),
            KeyNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            InvalidOperationException => (HttpStatusCode.BadRequest, exception.Message),
            _ => HandleSqlException(exception)
        };

        context.Response.StatusCode = (int)statusCode;

        var response = JsonSerializer.Serialize(new { message });
        await context.Response.WriteAsync(response);
    }

    private static (HttpStatusCode, string) HandleSqlException(Exception exception)
    {
        // Walk the exception chain to find SQL exceptions
        var inner = exception;
        while (inner != null)
        {
            if (inner is SqlException sqlEx)
            {
                // 2601 = unique index violation, 2627 = unique constraint violation
                if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    return (HttpStatusCode.Conflict, "Seat Already Reserved");

                return (HttpStatusCode.InternalServerError, "A database error occurred.");
            }
            inner = inner.InnerException;
        }

        return (HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again.");
    }
}