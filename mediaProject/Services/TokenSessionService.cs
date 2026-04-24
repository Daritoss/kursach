using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class TokenSessionService : ITokenSessionService
{
    private readonly IUserService _userService;

    public TokenSessionService(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<UserSession?> GetSessionAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var session = await _userService.GetSessionByTokenAsync(token);
        if (session == null || !session.IsActive)
            return null;

        if (session.ExpiresAt <= DateTime.UtcNow)
            return null;

        return session;
    }
}
