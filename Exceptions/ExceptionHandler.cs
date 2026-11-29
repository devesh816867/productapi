using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ProductApi.Exceptions
{
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;

        public ExceptionHandler(ILogger<ExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception, CancellationToken cancellationToken)
        {

            _logger.LogError(exception, "an unhandled exception occured");

            if ( exception is ApiException apiException)
            {
                httpContext.Response.StatusCode = apiException.StatusCode;
                await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = apiException.StatusCode,
                    Title = apiException.Message
                }, cancellationToken);

                return true;
            }           

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = 500,
                Title = "an unexpected error occured",
                Detail = "something went wrong",
            }, cancellationToken);
            return true;
        } 

    }
}
