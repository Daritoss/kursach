using System.Net.Http.Headers;
using mediaProject.Interfaces;

namespace mediaProject.Middleware;

public class TokenSessionMiddleware
{
    public const string HttpContextUserIdKey = "UserId";

    private readonly RequestDelegate _next;

    public TokenSessionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITokenSessionService tokenSessionService)
    {
        if (TryGetBearerToken(context.Request, out var token))
        {
            var session = await tokenSessionService.GetSessionAsync(token);
            if (session is { IsActive: true })
            {
                context.Items[HttpContextUserIdKey] = session.UserId;
            }
        }

        await _next(context);
    }

    private static bool TryGetBearerToken(HttpRequest request, out string token)
    {
        token = string.Empty;
        if (!request.Headers.TryGetValue("Authorization", out var raw))
            return false;

        if (!AuthenticationHeaderValue.TryParse(raw.ToString(), out var headerValue))
            return false;

        if (!"Bearer".Equals(headerValue.Scheme, StringComparison.OrdinalIgnoreCase))
            return false;

        if (string.IsNullOrWhiteSpace(headerValue.Parameter))
            return false;

        token = headerValue.Parameter;
        return true;
    }
}
