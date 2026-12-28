using Microsoft.AspNetCore.Diagnostics;

namespace ClinicManagement.Exeptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var result = exception is AppException  App ?
                Results.Problem(statusCode:App.StatusCode,detail:App.Message, instance:httpContext.Request.Path)
                : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "An Unexpected error occurred", instance:
                httpContext.Request.Path);

            await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}
