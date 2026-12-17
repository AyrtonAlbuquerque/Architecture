using Api.Abstractions.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Handlers
{
    public class ExceptionHandler(ILogService logService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await logService.LogErrorAsync(httpContext.Request, exception);

            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Server error",
                Status = httpContext.Response.StatusCode,
                Instance = httpContext.Request.Path
            }, cancellationToken);

            return true;
        }
    }
}