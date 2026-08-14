using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Features;

namespace payyadevara.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public Task Invoke(HttpContext context)
    {
        try
        {
            _next(context).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unhandled exception occurred while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);
            LogToFile(ex, context);
            HandleException(context, ex);
        }

        return Task.CompletedTask;
    }

    private static void LogToFile(Exception ex, HttpContext context)
    {
        var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
        Directory.CreateDirectory(logDirectory);
        var logFilePath = Path.Combine(
            logDirectory,
            $"error-log-{DateTime.Now:yyyy-MM-dd}.txt");
        var logMessage =
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " +
            $"{context.Request.Method} {context.Request.Path}{Environment.NewLine}" +
            $"Exception: {ex.Message}{Environment.NewLine}" +
            $"StackTrace: {ex.StackTrace}{Environment.NewLine}" +
            $"{new string('-', 80)}{Environment.NewLine}";
        File.AppendAllText(logFilePath, logMessage);
    }

    private void HandleException(HttpContext context, Exception ex)
    {
        var statusCode = ex switch
        {
            ArgumentException => HttpStatusCode.BadRequest,
            KeyNotFoundException => HttpStatusCode.NotFound,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            InvalidOperationException => HttpStatusCode.Conflict,
            _ => HttpStatusCode.InternalServerError
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        var response = new
        {
            statusCode = context.Response.StatusCode,
            message = statusCode == HttpStatusCode.InternalServerError
                ? "An unexpected error occurred. Please try again later."
                : ex.Message,
            detail = _environment.IsDevelopment() ? ex.Message : null
        };
        var bodyControl = context.Features.Get<IHttpBodyControlFeature>();
        if (bodyControl is not null)
        {
            bodyControl.AllowSynchronousIO = true;
        }

        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(response));
        context.Response.Body.Write(bytes, 0, bytes.Length);
    }
}
