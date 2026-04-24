namespace mediaProject.Enums;

/// <summary>
/// Статусы задачи
/// </summary>
public enum MediaTaskStatus
{
    /// <summary>
    /// Новая задача
    /// </summary>
    New,

    /// <summary>
    /// В работе
    /// </summary>
    InProgress,

    /// <summary>
    /// На проверке
    /// </summary>
    UnderReview,

    /// <summary>
    /// Принято
    /// </summary>
    Accepted,

    /// <summary>
    /// Опубликовано
    /// </summary>
    Published
}
