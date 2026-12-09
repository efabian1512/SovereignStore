using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SovereignStore.Application.Common;
using System.Text.Json;

namespace SovereignStore.Api.Middlewares
{
    public class CustomExceptionHandler : IExceptionHandler
    {

        private readonly ILogger<CustomExceptionHandler> _logger;
         
        public CustomExceptionHandler(ILogger<CustomExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

            var (statusCode, title, detail, errors) = exception switch
            {
                ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "Validation Error",
                "One or more validation failures occurred.",
                validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                         )
                ),

                NotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                "Resource Not Found",
                notFoundEx.Message,
                null
                ),

                ArgumentException argumentEx => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                argumentEx.Message,
                null
                ),

                ConflictException conflictEx => (
                 StatusCodes.Status409Conflict,
                 "Conflict",
                 conflictEx.Message,
                 null
                ),

                InvalidOperationException invalidOpEx => (
                StatusCodes.Status409Conflict,
                "Invalid Operation",
                invalidOpEx.Message,
                null
                ),

                FormatException or JsonException or BadHttpRequestException => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "The request payload is invalid or contains malformed data.",
                null
                ),

                _ => (
                StatusCodes.Status500InternalServerError,
                "Server Error",
                "An unexpected error occurred. Please try again later.",
                null
                )
            };

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            if (errors != null)
            {
                problemDetails.Extensions["errors"] = errors;
            }

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
