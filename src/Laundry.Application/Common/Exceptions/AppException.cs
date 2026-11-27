namespace Laundry.Application.Common.Exceptions;

/// <summary>
/// A deliberate, client-facing failure carrying a stable machine-readable code.
/// </summary>
public class AppException : Exception
{
    public AppException(string code, string message, int statusCode = 400, Exception? innerException = null)
        : base(message, innerException)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }

    public int StatusCode { get; }
}
