using Laundry.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Laundry.Api.Middleware;

/// <summary>
/// Converts unhandled exceptions into RFC 7807 responses with a stable business <c>code</c>.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                logger.LogError(exception, "Response already started; cannot write ProblemDetails.");
                throw;
            }

            var problem = CreateProblemDetails(context, exception);

            if (exception is AppException)
            {
                logger.LogWarning(exception, "Request failed with business code {Code}.", problem.Extensions["code"]);
            }
            else
            {
                logger.LogError(exception, "Unhandled exception while processing the request.");
            }

            context.Response.Clear();
            context.Response.StatusCode = problem.Status!.Value;
            context.Response.Headers[RequestContextMiddleware.HeaderName] = context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json");
        }
    }

    private static ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
    {
        var (status, code, detail) = exception switch
        {
            AppException appException => (
                appException.StatusCode,
                appException.Code,
                appException.Message),

            _ => (
                StatusCodes.Status500InternalServerError,
                "INTERNAL_SERVER_ERROR",
                "Vui lòng thử lại sau hoặc liên hệ quản trị viên.")
        };

        var problem = new ProblemDetails
        {
            Status = status,
            Title = GetTitle(status),
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = context.TraceIdentifier;

        return problem;
    }

    private static string GetTitle(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "Yêu cầu không hợp lệ.",
        StatusCodes.Status401Unauthorized => "Chưa xác thực.",
        StatusCodes.Status403Forbidden => "Không có quyền truy cập.",
        StatusCodes.Status404NotFound => "Không tìm thấy tài nguyên.",
        StatusCodes.Status409Conflict => "Xung đột dữ liệu.",
        StatusCodes.Status422UnprocessableEntity => "Dữ liệu không hợp lệ.",
        >= StatusCodes.Status500InternalServerError => "Đã xảy ra lỗi không mong muốn.",
        _ => "Yêu cầu thất bại."
    };
}
