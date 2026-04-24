using mediaProject.Enums;

namespace mediaProject.Models;

/// <summary>
/// Модель уведомления пользователя
/// </summary>
public class Notification
{
    /// <summary>
    /// Уникальный идентификатор уведомления
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID получателя уведомления
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Получатель уведомления
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Тип уведомления
    /// </summary>
    public NotificationType Type { get; set; }

    /// <summary>
    /// Заголовок уведомления
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Текст уведомления
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// ID связанной задачи
    /// </summary>
    public int? TaskId { get; set; }

    /// <summary>
    /// Связанная задача
    /// </summary>
    public MediaTask? Task { get; set; }

    /// <summary>
    /// Дата создания уведомления
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Прочитано ли уведомление
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Дата прочтения уведомления
    /// </summary>
    public DateTime? ReadAt { get; set; }
}
