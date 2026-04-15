using System.Diagnostics;

namespace TodoApi.Middleware;

// Her HTTP isteğinin method, path ve süresini (ms) konsola yazar
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        // Önce pipeline'ın geri kalanını çalıştır
        await _next(context);

        sw.Stop();

        _logger.LogInformation(
            "[{Method}] {Path} => {StatusCode} | {ElapsedMs}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            sw.ElapsedMilliseconds
        );
    }
}
