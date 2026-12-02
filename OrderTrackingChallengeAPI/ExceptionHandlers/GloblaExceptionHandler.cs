using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OrderTrackingChallengeAPI.ExceptionHandlers
{
    public class GloblaExceptionHandler : IExceptionHandler
    {
        private ILogger<GloblaExceptionHandler> _logger { get; }
        public GloblaExceptionHandler(ILogger<GloblaExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred.");
            string errorDetail = "An error occurred while processing your request.";
            switch (exception)
            {
                case HttpRequestException:
                    httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    errorDetail =  "Service is unavailable. Please try again later.";
                    break;
                case ArgumentException:
                    httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                    errorDetail = "Invalid argument provided. Please check your request and try again.";
                    break;
                case KeyNotFoundException:
                    httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                    errorDetail = "The requested resource was not found.";
                    break;
                default:
                    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }
            var problemDetails = new ProblemDetails
            {
                Status = httpContext.Response.StatusCode,
                Title = "An error occurred while processing your request.",
                Detail = errorDetail,
                Instance = httpContext.Request.Path
            };
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}
