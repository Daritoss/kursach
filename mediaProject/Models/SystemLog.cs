namespace mediaProject.Models;

/// <summary>
/// Модель системного лога
/// </summary>
public class SystemLog
{
    /// <summary>
    /// Уникальный идентификатор записи лога
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID пользователя, выполнившего действие
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Пользователь
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Действие
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Описание действия
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// IP-адрес
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Дата и время действия
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
