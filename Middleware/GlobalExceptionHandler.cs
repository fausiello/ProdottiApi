using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ProdottiApi.Middleware;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken ct)
    {
        logger.LogError(exception, "Unhandled: {Msg}", exception.Message);
        var problem = new ProblemDetails
        {
            Status = 500,
            Title = "Errore interno",
            Detail = context.RequestServices
                .GetRequiredService
                <IHostEnvironment>()
                .IsDevelopment()
                ? exception.Message
                : "Si è verificato un errore."
        };

        context.Response.StatusCode = 500;
        await context.Response
            .WriteAsJsonAsync(problem, ct);
        return true;
    }
}
