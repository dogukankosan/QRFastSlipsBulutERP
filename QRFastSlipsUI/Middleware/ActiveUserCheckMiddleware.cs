using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using QRFastSlipsUI.Data;
using QRFastSlipsUI.Models;

namespace QRFastSlipsUI.Middleware;

public class ActiveUserCheckMiddleware
{
    private readonly RequestDelegate _next;
    public ActiveUserCheckMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context, IUserRepository userRepository)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            string? idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out var userId))
            {
                User? user = await userRepository.GetByIdAsync(userId);
                // Kullanıcı silinmişse ya da pasife alınmışsa oturumu sonlandır
                if (user is null || !user.IsActive)
                {
                    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    context.Response.Redirect("/Account/Login");
                    return; // pipeline'ın devamını çalıştırma
                }
            }
        }
        await _next(context);
    }
}