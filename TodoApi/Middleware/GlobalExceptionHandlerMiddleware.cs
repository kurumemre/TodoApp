using System.Net;
using System.Text.Json;

namespace TodoApi.Middleware;

// Bonus: Tüm yakalanmamış exception'ları merkezi olarak ele alır.
// Her controller'a try-catch eklemek yerine tek noktadan yönetim sağlar.
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new
        {
            status = 500,
            message = "An unexpected error occurred.",
            // Production'da detay gösterme; development'ta göster
            detail = context.RequestServices
                .GetRequiredService<IWebHostEnvironment>()
                .IsDevelopment() ? ex.Message : null
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
