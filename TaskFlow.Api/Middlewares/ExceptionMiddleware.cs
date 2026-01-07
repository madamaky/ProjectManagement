using System.Text.Json;
using TaskFlow.Api.Responses;
using TaskFlow.Application.Exceptions;

namespace TaskFlow.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
                await HandleException(context, ex);
            }
        }

        private async Task HandleException(HttpContext context, Exception exception)
        {
            var (statusCode, response, logLevel) = exception switch
            {
                ValidationException ve => (
                    StatusCodes.Status400BadRequest,
                    new ErrorResponse
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = ve.Message,
                        Errors = ve.Errors
                    },
                    LogLevel.Warning
                ),

                NotFoundException nf => (
                    StatusCodes.Status404NotFound,
                    new ErrorResponse
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = nf.Message
                    },
                    LogLevel.Information
                ),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    new ErrorResponse
                    {
                        StatusCode = StatusCodes.Status500InternalServerError,
                        Message = "An unexpected error occurred."
                    },
                    LogLevel.Error
                )
            };

            _logger.Log(logLevel, exception, exception.Message);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
