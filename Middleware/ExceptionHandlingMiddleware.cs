using System.Net;
using System.Text.Json;
using ProductsApi.Common;
using ProductsApi.Exceptions;

namespace ProductsApi.Middleware
{
    /// <summary>
    /// Catches unhandled exceptions anywhere in the pipeline and converts
    /// them into a consistent JSON error response, so controllers don't
    /// need repetitive try/catch blocks.
    /// </summary>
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
                _logger.LogError(ex, "Unhandled exception while processing {Path}", context.Request.Path);

                var (statusCode, message) = ex switch
                {
                    NotFoundException => (HttpStatusCode.NotFound, ex.Message),
                    BadRequestException => (HttpStatusCode.BadRequest, ex.Message),
                    _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
                };

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)statusCode;

                var response = ApiResponse<object>.Fail(message);
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
