using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

using MovieCore.Exceptions;

namespace MovieApi.ExceptionHandlers
{
    public class BusinessExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var statusCode = exception switch
            {
                GenreNotFoundException =>
                    StatusCodes.Status400BadRequest,

                BusinessValidationException =>
                    StatusCodes.Status400BadRequest,

                BusinessRuleException =>
                    StatusCodes.Status409Conflict,

                _ => 0
            };

            if (statusCode == 0)
                return false;

            var errorCode = exception switch
            {
                GenreNotFoundException => "INVALID_GENRE",

                BusinessRuleException ex => ex.ErrorCode,

                _ => "UNKNOWN_ERROR"
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,

                Title = statusCode == 400
                    ? "Validation failed"
                    : "Business rule violation",

                Type = $"urn:movieapi:problem:{errorCode.ToLowerInvariant()}",

                Detail = exception.Message,

                Instance = httpContext.Request.Path.ToString()
            };

            problemDetails.Extensions["errorCode"] = errorCode;

            if (exception is GenreNotFoundException genreException)
            {
                problemDetails.Extensions["genreId"] =
                    genreException.GenreId;
            }

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }
    }
}
