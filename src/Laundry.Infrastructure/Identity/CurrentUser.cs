using System.Security.Claims;
using Laundry.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Laundry.Infrastructure.Identity;

/// <summary>
/// Reads the current user from the HTTP context. Claims are populated by JWT authentication.
/// </summary>
public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int? UserId
    {
        get
        {
            var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? Principal?.FindFirstValue("sub");

            return int.TryParse(value, out var userId) ? userId : null;
        }
    }

    public string? UserName => Principal?.FindFirstValue(ClaimTypes.Name)
                               ?? Principal?.FindFirstValue("name");
}
