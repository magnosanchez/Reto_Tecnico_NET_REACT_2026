using System.Net;
using System.Text.Json;
using Pedidos.Domain.Exceptions;

namespace Pedidos.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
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
                DomainException ex => (HttpStatusCode.BadRequest, ex.Message),
                NotFoundException ex => (HttpStatusCode.NotFound, ex.Message),
                ConflictException ex => (HttpStatusCode.Conflict, ex.Message),
                AuthenticationException ex => (HttpStatusCode.Unauthorized, ex.Message),
                _ => (HttpStatusCode.InternalServerError, "Ocurrió un error inesperado. Intenta nuevamente más tarde.")
            };

            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(exception, "Error no controlado en {Path}", context.Request.Path);
            else
                _logger.LogWarning("{ExceptionType} en {Path}: {Message}", exception.GetType().Name, context.Request.Path, exception.Message);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                status = (int)statusCode,
                message,
                traceId = context.TraceIdentifier,
                // Solo se exponen detalles técnicos en entorno de desarrollo
                detail = _env.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError
                    ? exception.ToString()
                    : null
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }
    }
}
