using mediaProject.Models;
using mediaProject.Enums;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса управления пользователями
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Регистрация нового пользователя
    /// </summary>
    Task<User> RegisterUserAsync(string login, string password, string fullName, string email);

    /// <summary>
    /// Создание сотрудника (только для руководителя)
    /// </summary>
    Task<User> CreateEmployeeAsync(string login, string password, string fullName, UserRole role, int requestingUserId, string? email = null);

    /// <summary>
    /// Авторизация пользователя
    /// </summary>
    Task<UserSession?> AuthenticateAsync(string login, string password);

    /// <summary>
    /// Назначение или изменение роли пользователя (только для Руководителя)
    /// </summary>
    Task<bool> AssignRoleAsync(int userId, UserRole role, int requestingUserId);

    /// <summary>
    /// Получение пользователя по ID
    /// </summary>
    Task<User?> GetUserByIdAsync(int userId);

    /// <summary>
    /// Получение всех пользователей
    /// </summary>
    Task<IEnumerable<User>> GetAllUsersAsync();

    /// <summary>
    /// Получение пользователей по роли
    /// </summary>
    Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role);

    /// <summary>
    /// Блокировка учетной записи пользователя (для Технического администратора)
    /// </summary>
    Task<bool> BlockUserAsync(int userId, int requestingUserId);

    /// <summary>
    /// Разблокировка учетной записи пользователя
    /// </summary>
    Task<bool> UnblockUserAsync(int userId, int requestingUserId);

    /// <summary>
    /// Обновление логина/пароля сотрудника (только для руководителя)
    /// </summary>
    Task<bool> UpdateEmployeeCredentialsAsync(int userId, string? login, string? password, int requestingUserId);

    /// <summary>
    /// Удаление сотрудника (soft delete, только для руководителя)
    /// </summary>
    Task<bool> DeleteEmployeeAsync(int userId, int requestingUserId);

    /// <summary>
    /// Обновление последней активности пользователя
    /// </summary>
    Task UpdateLastActivityAsync(int userId);

    /// <summary>
    /// Валидация сессии пользователя
    /// </summary>
    Task<bool> ValidateSessionAsync(string token);

    /// <summary>
    /// Получение сессии по токену
    /// </summary>
    Task<UserSession?> GetSessionByTokenAsync(string token);

    /// <summary>
    /// Завершение сессии пользователя
    /// </summary>
    Task LogoutAsync(string token);
}
