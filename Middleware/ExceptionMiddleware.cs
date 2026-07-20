using System.Net;
using System.Text.Json;
using WebApplication2.Models;
namespace WebApplication2.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    
    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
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
            _logger.LogError(ex, ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var response = new ErrorResponse
            {
                StatusCode = context.Response.StatusCode,
                Message = "Внутренняя ошибка сервера"
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}