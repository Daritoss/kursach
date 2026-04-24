using mediaProject.Models;
using mediaProject.Enums;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса уведомлений
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Создание уведомления
    /// </summary>
    Task<Notification> CreateNotificationAsync(int userId, NotificationType type, string title, string message, int? taskId = null);

    /// <summary>
    /// Получение всех уведомлений пользователя
    /// </summary>
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);

    /// <summary>
    /// Получение непрочитанных уведомлений пользователя
    /// </summary>
    Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId);

    /// <summary>
    /// Отметка уведомления как прочитанного
    /// </summary>
    Task<bool> MarkAsReadAsync(int notificationId);

    /// <summary>
    /// Отметка всех уведомлений пользователя как прочитанных
    /// </summary>
    Task<bool> MarkAllAsReadAsync(int userId);

    /// <summary>
    /// Автоматическое уведомление о назначении новой задачи
    /// </summary>
    Task NotifyNewTaskAssignedAsync(int assigneeId, int taskId);

    /// <summary>
    /// Автоматическое уведомление о сдаче задачи на проверку
    /// </summary>
    Task NotifyTaskSubmittedForReviewAsync(int reviewerId, int taskId);

    /// <summary>
    /// Автоматическое напоминание о приближающемся дедлайне
    /// </summary>
    Task NotifyDeadlineApproachingAsync(int assigneeId, int taskId);

    /// <summary>
    /// Автоматическое уведомление о просроченной задаче
    /// </summary>
    Task NotifyTaskOverdueAsync(int assigneeId, int taskId);

    /// <summary>
    /// Уведомление о возврате задачи на доработку
    /// </summary>
    Task NotifyTaskReturnedAsync(int assigneeId, int taskId);

    /// <summary>
    /// Уведомление о принятии задачи
    /// </summary>
    Task NotifyTaskAcceptedAsync(int assigneeId, int taskId);

    /// <summary>
    /// Удаление уведомления
    /// </summary>
    Task<bool> DeleteNotificationAsync(int notificationId);
}
