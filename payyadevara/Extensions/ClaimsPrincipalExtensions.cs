using System.Security.Claims;

namespace payyadevara.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserID(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var userID)
            ? userID
            : throw new UnauthorizedAccessException("The user identity is invalid.");
    }
}