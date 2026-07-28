using DocumentProcessor.Infrastructure.Exceptions;
using DocumentProcessor.Models;
using System.Text.Json;

namespace DocumentProcessor.Infrastructure.Middleware
{
    /// Middleware that catches unhandled exceptions anywhere in the request pipeline.
    /// This prevents the application from returning HTML error pages or exposing
    /// sensitive exception details to clients.
    public class ExceptionHandlingMiddleware
    {
        // The next middleware in the request pipeline.
        private readonly RequestDelegate _next;

        // Logger used to record unexpected exceptions.
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        /// ASP.NET Core injects the next middleware and logger automatically.
        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// This method is executed for every incoming HTTP request.
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Continue to the next middleware/controller.
                await _next(context);
            }
            catch (Exception ex)
            {
                // If anything below us throws an exception,
                // we handle it here.
                await HandleExceptionAsync(context, ex);
            }
        }

        /// Logs the exception and returns a standardized JSON response.
        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception
            )
        {
            _logger.LogError(
                exception,
                "An exception occurred while processing the request.");

            var statusCode = exception switch
            {
                DocumentValidationException =>
                    StatusCodes.Status400BadRequest,

                _ =>
                    StatusCodes.Status500InternalServerError
            };


            var message = exception switch
            {
                DocumentValidationException =>
                    exception.Message,

                _ =>
                    "An unexpected error occurred while processing your request."
            };


            var response = new ApiErrorResponse
            {
                StatusCode = statusCode,
                Message = message,
                TraceId = context.TraceIdentifier
            };


            context.Response.ContentType = "application/json";

            context.Response.StatusCode = statusCode;


            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
