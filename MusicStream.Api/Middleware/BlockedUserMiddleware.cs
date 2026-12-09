using System.Security.Claims;
using System.Text.Json;
using MusicStream.Api.Data.Interfaces;

namespace MusicStream.Api.Middleware;

public class BlockedUserMiddleware
{
    private readonly RequestDelegate _next;

    public BlockedUserMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IUserRepository userRepo)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out var userId))
            {
                var user = await userRepo.GetByIdAsync(userId);
                if (user is null || user.IsBlocked)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(JsonSerializer.Serialize(new
                    {
                        error = "Аккаунт заблокирован"
                    }));
                    return;
                }
            }
        }

        await _next(context);
    }
}
