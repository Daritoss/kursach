namespace mediaProject.Enums;

/// <summary>
/// Типы уведомлений
/// </summary>
public enum NotificationType
{
    /// <summary>
    /// Назначена новая задача
    /// </summary>
    NewTaskAssigned,

    /// <summary>
    /// Задача сдана на проверку
    /// </summary>
    TaskSubmittedForReview,

    /// <summary>
    /// Приближается дедлайн (за 1 день)
    /// </summary>
    DeadlineApproaching,

    /// <summary>
    /// Задача просрочена
    /// </summary>
    TaskOverdue,

    /// <summary>
    /// Задача возвращена на доработку
    /// </summary>
    TaskReturnedForRevision,

    /// <summary>
    /// Задача принята
    /// </summary>
    TaskAccepted
}
