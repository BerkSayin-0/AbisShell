namespace Abis.Shell.Web.Middleware;
public class JwtCookieAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public JwtCookieAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Cookies.TryGetValue("AbisShell.AuthToken", out var token))
        {
            context.Request.Headers["Authorization"] = $"Bearer {token}";
        }

        await _next(context);
    }
}