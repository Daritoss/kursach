using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class InMemoryUserService : IUserService
{
    private readonly InMemoryStore _store;

    public InMemoryUserService(InMemoryStore store)
    {
        _store = store;
        _store.SeedIfEmpty();
    }

    public Task<User> RegisterUserAsync(string login, string password, string fullName, string email)
    {
        if (_store.Users.Values.Any(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Пользователь с таким логином уже существует");

        var user = new User
        {
            Id = _store.NextUserId(),
            Login = login,
            PasswordHash = InMemoryStore.Hash(password),
            FullName = fullName,
            Email = email,
            Role = UserRole.Journalist,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _store.Users[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task<User> CreateEmployeeAsync(string login, string password, string fullName, UserRole role, int requestingUserId, string? email = null)
    {
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            throw new UnauthorizedAccessException("Недостаточно прав");

        if (_store.Users.Values.Any(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Пользователь с таким логином уже существует");

        var user = new User
        {
            Id = _store.NextUserId(),
            Login = login,
            PasswordHash = InMemoryStore.Hash(password),
            FullName = fullName,
            Email = string.IsNullOrWhiteSpace(email) ? $"{login}@local" : email,
            Role = role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _store.Users[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task<UserSession?> AuthenticateAsync(string login, string password)
    {
        var user = _store.Users.Values.FirstOrDefault(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase));
        if (user == null || !user.IsActive)
            return Task.FromResult<UserSession?>(null);

        if (!InMemoryStore.Verify(password, user.PasswordHash))
            return Task.FromResult<UserSession?>(null);

        var token = Convert.ToHexString(Guid.NewGuid().ToByteArray());
        var now = DateTime.UtcNow;

        var session = new UserSession
        {
            Id = _store.NextSessionId(),
            UserId = user.Id,
            User = user,
            Token = token,
            CreatedAt = now,
            LastActivityAt = now,
            ExpiresAt = now.AddHours(8),
            IsActive = true
        };

        _store.SessionsById[session.Id] = session;
        _store.SessionIdByToken[session.Token] = session.Id;

        return Task.FromResult<UserSession?>(session);
    }

    public Task<bool> AssignRoleAsync(int userId, UserRole role, int requestingUserId)
    {
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(userId, out var user))
            return Task.FromResult(false);

        user.Role = role;
        return Task.FromResult(true);
    }

    public Task<User?> GetUserByIdAsync(int userId)
    {
        _store.Users.TryGetValue(userId, out var user);
        return Task.FromResult(user);
    }

    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult<IEnumerable<User>>(_store.Users.Values.OrderBy(u => u.Id).ToArray());
    }

    public Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role)
    {
        return Task.FromResult<IEnumerable<User>>(_store.Users.Values.Where(u => u.Role == role).ToArray());
    }

    public Task<bool> BlockUserAsync(int userId, int requestingUserId)
    {
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(userId, out var user))
            return Task.FromResult(false);

        user.IsActive = false;
        return Task.FromResult(true);
    }

    public Task<bool> UnblockUserAsync(int userId, int requestingUserId)
    {
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(userId, out var user))
            return Task.FromResult(false);

        user.IsActive = true;
        return Task.FromResult(true);
    }

    public Task<bool> UpdateEmployeeCredentialsAsync(int userId, string? login, string? password, int requestingUserId)
    {
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(userId, out var user) || user.Role == UserRole.Director)
            return Task.FromResult(false);

        if (!string.IsNullOrWhiteSpace(login))
        {
            var normalizedLogin = login.Trim();
            var loginExists = _store.Users.Values.Any(u => u.Id != userId && string.Equals(u.Login, normalizedLogin, StringComparison.OrdinalIgnoreCase));
            if (loginExists)
                throw new InvalidOperationException("Пользователь с таким логином уже существует");

            user.Login = normalizedLogin;
        }

        if (!string.IsNullOrWhiteSpace(password))
        {
            user.PasswordHash = InMemoryStore.Hash(password);
        }

        return Task.FromResult(true);
    }

    public Task<bool> DeleteEmployeeAsync(int userId, int requestingUserId)
    {
        if (!_store.Users.TryGetValue(requestingUserId, out var requester) || requester.Role != UserRole.Director)
            return Task.FromResult(false);

        if (!_store.Users.TryGetValue(userId, out var user) || user.Role == UserRole.Director)
            return Task.FromResult(false);

        user.IsActive = false;

        var activeSessions = _store.SessionsById.Values.Where(s => s.UserId == userId && s.IsActive).ToList();
        foreach (var session in activeSessions)
        {
            session.IsActive = false;
            _store.SessionIdByToken.TryRemove(session.Token, out _);
        }

        return Task.FromResult(true);
    }

    public Task UpdateLastActivityAsync(int userId)
    {
        if (_store.Users.TryGetValue(userId, out var user))
            user.LastActivity = DateTime.UtcNow;

        return Task.CompletedTask;
    }

    public Task<bool> ValidateSessionAsync(string token)
    {
        return Task.FromResult(GetActiveSession(token) != null);
    }

    public Task<UserSession?> GetSessionByTokenAsync(string token)
    {
        return Task.FromResult(GetActiveSession(token));
    }

    public Task LogoutAsync(string token)
    {
        var session = GetActiveSession(token);
        if (session != null)
        {
            session.IsActive = false;
            _store.SessionIdByToken.TryRemove(token, out _);
        }

        return Task.CompletedTask;
    }

    private UserSession? GetActiveSession(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        if (!_store.SessionIdByToken.TryGetValue(token, out var sessionId))
            return null;

        if (!_store.SessionsById.TryGetValue(sessionId, out var session))
            return null;

        if (!session.IsActive)
            return null;

        if (session.ExpiresAt <= DateTime.UtcNow)
            return null;

        session.LastActivityAt = DateTime.UtcNow;
        return session;
    }
}
