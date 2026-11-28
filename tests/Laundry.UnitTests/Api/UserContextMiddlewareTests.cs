using System.Security.Claims;
using Laundry.Api.Middleware;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace Laundry.UnitTests.Api;

public sealed class UserContextMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenUserHasSubClaim_PushesUserIdIntoLogContext()
    {
        var sink = new CollectingSink();
        using var logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Sink(sink)
            .CreateLogger();

        var context = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", "42")],
                authenticationType: "test"))
        };

        var middleware = new UserContextMiddleware(_ =>
        {
            logger.Information("Handling request.");
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        var logEvent = Assert.Single(sink.Events);
        var userId = Assert.IsType<ScalarValue>(logEvent.Properties["UserId"]);
        Assert.Equal("42", userId.Value);
    }

    private sealed class CollectingSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }
}
