using Microsoft.AspNetCore.Mvc;
using mediaProject.Interfaces;

namespace mediaProject.Controllers;

/// <summary>
/// Контроллер для работы с уведомлениями
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(INotificationService notificationService, ILogger<NotificationsController> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Получение всех уведомлений текущего пользователя
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetUserNotifications()
    {
        try
        {
            var userId = GetCurrentUserId();
            var notifications = await _notificationService.GetUserNotificationsAsync(userId);
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении уведомлений");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Получение непрочитанных уведомлений
    /// </summary>
    [HttpGet("unread")]
    public async Task<IActionResult> GetUnreadNotifications()
    {
        try
        {
            var userId = GetCurrentUserId();
            var notifications = await _notificationService.GetUnreadNotificationsAsync(userId);
            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении непрочитанных уведомлений");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Отметка уведомления как прочитанного
    /// </summary>
    [HttpPost("{id}/mark-read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        try
        {
            var success = await _notificationService.MarkAsReadAsync(id);
            if (!success)
                return NotFound(new { error = "Уведомление не найдено" });

            return Ok(new { message = "Уведомление отмечено как прочитанное" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при отметке уведомления");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Отметка всех уведомлений как прочитанных
    /// </summary>
    [HttpPost("mark-all-read")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _notificationService.MarkAllAsReadAsync(userId);
            
            return Ok(new { message = "Все уведомления отмечены как прочитанные" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при отметке уведомлений");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Удаление уведомления
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        try
        {
            var success = await _notificationService.DeleteNotificationAsync(id);
            if (!success)
                return NotFound(new { error = "Уведомление не найдено" });

            return Ok(new { message = "Уведомление удалено" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении уведомления");
            return BadRequest(new { error = ex.Message });
        }
    }

    private int GetCurrentUserId()
    {
        if (HttpContext.Items.TryGetValue(Middleware.TokenSessionMiddleware.HttpContextUserIdKey, out var userIdObj)
            && userIdObj is int userId)
        {
            return userId;
        }

        throw new UnauthorizedAccessException("Необходима авторизация");
    }
}
