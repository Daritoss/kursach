namespace mediaProject.Models;

/// <summary>
/// Модель сессии пользователя для управления авторизацией
/// </summary>
public class UserSession
{
    /// <summary>
    /// Уникальный идентификатор сессии
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID пользователя
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Пользователь
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Токен сессии
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Дата создания сессии
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата истечения сессии
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Дата последней активности в сессии
    /// </summary>
    public DateTime LastActivityAt { get; set; }

    /// <summary>
    /// Активна ли сессия
    /// </summary>
    public bool IsActive { get; set; } = true;
}
