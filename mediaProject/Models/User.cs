using mediaProject.Enums;

namespace mediaProject.Models;

/// <summary>
/// Модель пользователя системы
/// </summary>
public class User
{
    /// <summary>
    /// Уникальный идентификатор пользователя
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Логин для входа в систему
    /// </summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>
    /// Хэш пароля (зашифрованный с использованием BCrypt)
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Полное имя пользователя
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email для уведомлений
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Роль пользователя в системе
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Дата регистрации
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Активен ли аккаунт
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Дата последней активности
    /// </summary>
    public DateTime? LastActivity { get; set; }

    /// <summary>
    /// ID рубрики, если пользователь является продюсером
    /// </summary>
    public int? SectionId { get; set; }

    /// <summary>
    /// Рубрика, которой управляет продюсер
    /// </summary>
    public Section? ManagedSection { get; set; }

    /// <summary>
    /// Задачи, назначенные пользователю
    /// </summary>
    public ICollection<MediaTask> AssignedTasks { get; set; } = new List<MediaTask>();
}
