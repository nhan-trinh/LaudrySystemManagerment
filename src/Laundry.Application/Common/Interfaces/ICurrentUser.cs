namespace Laundry.Application.Common.Interfaces;

/// <summary>
/// Ambient information about the caller of the current request.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    int? UserId { get; }

    string? UserName { get; }
}
