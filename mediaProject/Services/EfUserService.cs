using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class EfUserService : IUserService
{
    private readonly MediaDbContext _db;

    public EfUserService(MediaDbContext db)
    {
        _db = db;
    }

    public async Task<User> RegisterUserAsync(string login, string password, string fullName, string email)
    {
        var normalizedLogin = login.Trim();
        var exists = await _db.Users.AnyAsync(u => u.Login.ToLower() == normalizedLogin.ToLower());
        if (exists)
            throw new InvalidOperationException("Пользователь с таким логином уже существует");

        var user = new User
        {
            Login = normalizedLogin,
            PasswordHash = Hash(password),
            FullName = fullName,
            Email = email,
            Role = UserRole.Journalist,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User> CreateEmployeeAsync(string login, string password, string fullName, UserRole role, int requestingUserId, string? email = null)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            throw new UnauthorizedAccessException("Недостаточно прав");

        var normalizedLogin = login.Trim();
        var exists = await _db.Users.AnyAsync(u => u.Login.ToLower() == normalizedLogin.ToLower());
        if (exists)
            throw new InvalidOperationException("Пользователь с таким логином уже существует");

        var user = new User
        {
            Login = normalizedLogin,
            PasswordHash = Hash(password),
            FullName = fullName,
            Email = string.IsNullOrWhiteSpace(email) ? $"{normalizedLogin}@local" : email,
            Role = role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<UserSession?> AuthenticateAsync(string login, string password)
    {
        var normalizedLogin = login.Trim();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login.ToLower() == normalizedLogin.ToLower());
        if (user == null || !user.IsActive)
            return null;

        if (!Verify(password, user.PasswordHash))
            return null;

        var now = DateTime.UtcNow;
        var session = new UserSession
        {
            UserId = user.Id,
            User = user,
            Token = Convert.ToHexString(Guid.NewGuid().ToByteArray()),
            CreatedAt = now,
            LastActivityAt = now,
            ExpiresAt = now.AddHours(8),
            IsActive = true
        };

        _db.UserSessions.Add(session);
        await _db.SaveChangesAsync();
        return session;
    }

    public async Task<bool> AssignRoleAsync(int userId, UserRole role, int requestingUserId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return false;

        user.Role = role;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateEmployeeCredentialsAsync(int userId, string? login, string? password, int requestingUserId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null || user.Role == UserRole.Director)
            return false;

        if (!string.IsNullOrWhiteSpace(login))
        {
            var normalizedLogin = login.Trim();
            var loginExists = await _db.Users.AnyAsync(u => u.Id != userId && u.Login.ToLower() == normalizedLogin.ToLower());
            if (loginExists)
                throw new InvalidOperationException("Пользователь с таким логином уже существует");

            user.Login = normalizedLogin;
        }

        if (!string.IsNullOrWhiteSpace(password))
        {
            user.PasswordHash = Hash(password);
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteEmployeeAsync(int userId, int requestingUserId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null || user.Role == UserRole.Director)
            return false;

        user.IsActive = false;

        var sessions = await _db.UserSessions.Where(s => s.UserId == userId && s.IsActive).ToListAsync();
        foreach (var session in sessions)
        {
            session.IsActive = false;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public Task<User?> GetUserByIdAsync(int userId)
    {
        return _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _db.Users.OrderBy(u => u.Id).ToListAsync();
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role)
    {
        return await _db.Users.Where(u => u.Role == role).ToListAsync();
    }

    public async Task<bool> BlockUserAsync(int userId, int requestingUserId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return false;

        user.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnblockUserAsync(int userId, int requestingUserId)
    {
        var requester = await _db.Users.FirstOrDefaultAsync(u => u.Id == requestingUserId);
        if (requester == null || requester.Role != UserRole.Director)
            return false;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return false;

        user.IsActive = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task UpdateLastActivityAsync(int userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user != null)
        {
            user.LastActivity = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<bool> ValidateSessionAsync(string token)
    {
        return await GetActiveSessionAsync(token) != null;
    }

    public async Task<UserSession?> GetSessionByTokenAsync(string token)
    {
        return await GetActiveSessionAsync(token);
    }

    public async Task LogoutAsync(string token)
    {
        var session = await _db.UserSessions.FirstOrDefaultAsync(s => s.Token == token && s.IsActive);
        if (session != null)
        {
            session.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }

    private async Task<UserSession?> GetActiveSessionAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var session = await _db.UserSessions
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Token == token && s.IsActive);

        if (session == null || session.ExpiresAt <= DateTime.UtcNow)
            return null;

        session.LastActivityAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return session;
    }

    private static string Hash(string password)
    {
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }

    private static bool Verify(string password, string hash)
    {
        return Hash(password) == hash;
    }
}
