using CardGame.Contracts;
using CardGameServer.Options;
using Microsoft.Extensions.Options;

namespace CardGameServer.Middlewares;

public sealed class ClientVersionMiddleware(
    RequestDelegate next,
    IOptions<ClientVersionOptions> options,
    ILogger<ClientVersionMiddleware> logger)
{
    private const string ClientVersionHeader = "Client-Version";

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkip(context))
        {
            logger.LogInformation("Skipping client version check");
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ClientVersionHeader, out var version))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            logger.LogError("Client-Version header is required");
            await context.Response.WriteAsJsonAsync(new {
                error = "client_version_required",
                message = "Client-Version header is required"
            });
            return;
        }

        if (version.ToString() != options.Value.RequiredVersion)
        {
            context.Response.StatusCode = StatusCodes.Status426UpgradeRequired;
            logger.LogError("Client update is required");
            await context.Response.WriteAsJsonAsync(new ClientUpdateRequiredResponse
            {
                RequiredVersion = options.Value.RequiredVersion,
                CurrentVersion = version.ToString()
            });
            return;
        }

        await next(context);
    }

    private bool ShouldSkip(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";

        return path.StartsWith("/swagger") || path.StartsWith("/api/version");
    }
}