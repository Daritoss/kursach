namespace mediaProject.DTOs;

/// <summary>
/// DTO для отображения уведомления
/// </summary>
public class NotificationDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? TaskId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}
