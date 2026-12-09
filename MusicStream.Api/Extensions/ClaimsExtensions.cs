using System.Security.Claims;

namespace MusicStream.Api.Extensions;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id)
            ? id
            : throw new UnauthorizedAccessException("Идентификатор пользователя отсутствует в токене");
    }
}
