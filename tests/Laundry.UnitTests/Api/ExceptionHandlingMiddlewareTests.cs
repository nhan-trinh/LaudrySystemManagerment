using System.Text.Json;
using Laundry.Api.Middleware;
using Laundry.Application.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Laundry.UnitTests.Api;

public sealed class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenBusinessExceptionThrown_ReturnsProblemDetailsWithCode()
    {
        var context = CreateHttpContext();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new AppException(
                "PHONE_ALREADY_EXISTS",
                "Số điện thoại đã được sử dụng.",
                409),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);

        using var document = await ReadResponseAsync(context);

        Assert.Equal("PHONE_ALREADY_EXISTS", document.RootElement.GetProperty("code").GetString());
        Assert.Equal(409, document.RootElement.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task InvokeAsync_WhenUnexpectedExceptionThrown_HidesDetails()
    {
        var context = CreateHttpContext();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new InvalidOperationException("database password is hunter2"),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);

        using var document = await ReadResponseAsync(context);

        Assert.Equal("INTERNAL_SERVER_ERROR", document.RootElement.GetProperty("code").GetString());
        Assert.DoesNotContain("hunter2", document.RootElement.ToString());
    }

    private static DefaultHttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<JsonDocument> ReadResponseAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonDocument.ParseAsync(context.Response.Body);
    }
}
