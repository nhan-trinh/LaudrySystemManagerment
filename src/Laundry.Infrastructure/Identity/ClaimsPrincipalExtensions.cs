using System.Security.Claims;

namespace Laundry.Infrastructure.Identity;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Reads the user id from the claim shape used by the API (JWT <c>sub</c> or mapped name identifier).
    /// </summary>
    public static string? GetUserId(this ClaimsPrincipal principal)
    {
        return principal.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? principal.FindFirstValue("sub");
    }
}
