using Microsoft.EntityFrameworkCore;
using mediaProject.Data;
using mediaProject.Enums;
using mediaProject.Interfaces;
using mediaProject.Models;

namespace mediaProject.Services;

public class EfNotificationService : INotificationService
{
    private readonly MediaDbContext _db;

    public EfNotificationService(MediaDbContext db)
    {
        _db = db;
    }

    public async Task<Notification> CreateNotificationAsync(int userId, NotificationType type, string title, string message, int? taskId = null)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            throw new InvalidOperationException("Пользователь не найден");

        var notification = new Notification
        {
            UserId = userId,
            User = user,
            Type = type,
            Title = title,
            Message = message,
            TaskId = taskId,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();
        return notification;
    }

    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(int userId)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> MarkAsReadAsync(int notificationId)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId);
        if (notification == null)
            return false;

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarkAllAsReadAsync(int userId)
    {
        var notifications = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public Task NotifyNewTaskAssignedAsync(int assigneeId, int taskId)
    {
        return CreateNotificationAsync(assigneeId, NotificationType.NewTaskAssigned, "Новая задача", "Вам назначена новая задача.", taskId);
    }

    public Task NotifyTaskSubmittedForReviewAsync(int reviewerId, int taskId)
    {
        return CreateNotificationAsync(reviewerId, NotificationType.TaskSubmittedForReview, "Задача на проверке", "Задача отправлена на проверку.", taskId);
    }

    public Task NotifyDeadlineApproachingAsync(int assigneeId, int taskId)
    {
        return CreateNotificationAsync(assigneeId, NotificationType.DeadlineApproaching, "Дедлайн близко", "Срок выполнения задачи скоро истечет.", taskId);
    }

    public Task NotifyTaskOverdueAsync(int assigneeId, int taskId)
    {
        return CreateNotificationAsync(assigneeId, NotificationType.TaskOverdue, "Задача просрочена", "Срок выполнения задачи истек.", taskId);
    }

    public Task NotifyTaskReturnedAsync(int assigneeId, int taskId)
    {
        return CreateNotificationAsync(assigneeId, NotificationType.TaskReturnedForRevision, "Задача возвращена", "Задача возвращена на доработку.", taskId);
    }

    public Task NotifyTaskAcceptedAsync(int assigneeId, int taskId)
    {
        return CreateNotificationAsync(assigneeId, NotificationType.TaskAccepted, "Задача принята", "Задача принята.", taskId);
    }

    public async Task<bool> DeleteNotificationAsync(int notificationId)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId);
        if (notification == null)
            return false;

        _db.Notifications.Remove(notification);
        await _db.SaveChangesAsync();
        return true;
    }
}
