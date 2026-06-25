using Microsoft.AspNetCore.Diagnostics;
using FluentValidation;
using ECommerce.Shared.Exceptions;

namespace ECommerce.Api.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IProblemDetailsService _problemDetailsService;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IProblemDetailsService problemDetailsService)
        {
            _logger = logger;
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode;
            string title;

            // handle validation exception
            if (exception is ValidationException validationException)
            {
                statusCode = StatusCodes.Status400BadRequest;
                title = "Validation Error";
            }
            else if (exception is AppException appException)
            {
                statusCode = (int)appException.StatusCode;
                title = appException.StatusCode.ToString();
            }
            else
            {
                statusCode = StatusCodes.Status500InternalServerError;
                title = "Internal Server Error";
            }

            // Logging
            if (statusCode < 500)
            {
                _logger.LogWarning(
                    exception,
                    "Client error {StatusCode} on {Method} {Path} TraceId: {TraceId}",
                    statusCode,
                    context.Request.Method,
                    context.Request.Path,
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogError(
                    exception,
                    "Server error on {Method} {Path} TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.TraceIdentifier);
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = $"https://httpstatuses.com/{statusCode}",
                Instance = context.Request.Path,
                Detail = GetSafeErrorMessage(exception, context)
            };

            problemDetails.Extensions["traceId"] = context.TraceIdentifier;
            problemDetails.Extensions["timeStamp"] = DateTime.UtcNow;

            //  add validation errors
            if (exception is ValidationException validationEx)
            {
                var errors = validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                problemDetails.Extensions["errors"] = errors;
            }

            await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = problemDetails
            });

            return true;
        }

        private static string? GetSafeErrorMessage(Exception exception, HttpContext context)
        {
            var environment = context.RequestServices.GetRequiredService<IHostEnvironment>();

            if (environment.IsDevelopment())
            {
                return exception.Message;
            }

            return exception is AppException
                ? exception.Message
                : "an unexpected error occurred";
        }
    }
}