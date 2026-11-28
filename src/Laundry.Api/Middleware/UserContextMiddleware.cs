using Laundry.Infrastructure.Identity;
using Serilog.Context;

namespace Laundry.Api.Middleware;

/// <summary>
/// Adds the authenticated user id to log events emitted by downstream middleware and handlers.
/// The request-completion event is enriched separately in <c>Program.cs</c>.
/// When authentication is enabled, register this after <c>UseAuthentication()</c>.
/// </summary>
public sealed class UserContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var userId = context.User.GetUserId();

        if (string.IsNullOrWhiteSpace(userId))
        {
            await next(context);
            return;
        }

        using (LogContext.PushProperty("UserId", userId))
        {
            await next(context);
        }
    }
}
