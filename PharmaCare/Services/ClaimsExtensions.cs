using System.Security.Claims;

namespace PharmaCare.Services;

public static class ClaimsExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }

    public static bool IsOwnerOrAdmin(this ClaimsPrincipal user, Guid ownerId)
    {
        return user.IsInRole("admin") || user.GetUserId() == ownerId;
    }
}
