using mediaProject.Models;

namespace mediaProject.Interfaces;

public interface ITokenSessionService
{
    Task<UserSession?> GetSessionAsync(string token);
}
