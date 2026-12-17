using Microsoft.AspNetCore.Mvc;
using MovieCore.Exceptions;

namespace MovieApi.Middleware
{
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
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                    throw;

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            var statusCode = exception switch
            {
                NotFoundException =>
                    StatusCodes.Status404NotFound,

                BadRequestException =>
                    StatusCodes.Status400BadRequest,

                GenreNotFoundException =>
                    StatusCodes.Status400BadRequest,

                BusinessValidationException =>
                    StatusCodes.Status400BadRequest,

                UnauthorizedException =>
                    StatusCodes.Status401Unauthorized,

                NotAcceptableException =>
                    StatusCodes.Status406NotAcceptable,

                BusinessRuleException =>
                    StatusCodes.Status409Conflict,

                _ =>
                    StatusCodes.Status500InternalServerError
            };

            var title = statusCode switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                406 => "Not Acceptable",
                409 => "Conflict",
                _ => "Internal Server Error"
            };

            if (statusCode >= 500)
            {
                _logger.LogError(
                    exception,
                    "Unexpected error for {Method} {Path}. " +
                    "TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    "Request failed. Status: {StatusCode}, " +
                    "Path: {Path}, Message: {Message}, " +
                    "TraceId: {TraceId}",
                    statusCode,
                    context.Request.Path,
                    exception.Message,
                    context.TraceIdentifier);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Type = exception is BusinessRuleException business
                    ? $"urn:movieapi:problem:{business.ErrorCode.ToLowerInvariant()}"
                    : "about:blank",
                Title = title,

                Detail = statusCode == 500
                    ? "An unexpected error occurred."
                    : exception.Message,

                Instance = context.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                context.TraceIdentifier;

            if (exception is BusinessRuleException businessException)
            {
                problemDetails.Extensions["errorCode"] =
                    businessException.ErrorCode;
            }

            if (exception is GenreNotFoundException genreException)
            {
                problemDetails.Extensions["genreId"] =
                    genreException.GenreId;

                problemDetails.Extensions["errorCode"] =
                    "INVALID_GENRE";
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
    }
}
