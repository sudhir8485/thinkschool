using Microsoft.AspNetCore.Diagnostics;

namespace QuotesApi.Extensions;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Unhandled exception on {Path}",
            context.Request.Path);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        await Results.Problem(
            statusCode: 500,
            title: "Internal Server Error",
            detail: "Something went wrong. Please try again."
        ).ExecuteAsync(context);

        return true;
    }
}