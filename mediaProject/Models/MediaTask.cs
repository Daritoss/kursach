using TaskStatusEnum = mediaProject.Enums.MediaTaskStatus;

namespace mediaProject.Models;

/// <summary>
/// Модель задачи медиацентра
/// </summary>
public class MediaTask
{
    /// <summary>
    /// Уникальный идентификатор задачи
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задачи
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание задачи (техническое задание)
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// ID ответственного исполнителя
    /// </summary>
    public int AssigneeId { get; set; }

    /// <summary>
    /// Ответственный исполнитель
    /// </summary>
    public User Assignee { get; set; } = null!;

    /// <summary>
    /// Дата создания задачи
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Крайний срок выполнения (дедлайн)
    /// </summary>
    public DateTime Deadline { get; set; }

    /// <summary>
    /// Текущий статус задачи
    /// </summary>
    public TaskStatusEnum Status { get; set; }

    /// <summary>
    /// ID рубрики, к которой относится задача
    /// </summary>
    public int SectionId { get; set; }

    /// <summary>
    /// Рубрика задачи
    /// </summary>
    public Section Section { get; set; } = null!;

    /// <summary>
    /// Дата последнего обновления
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Прикрепленные файлы к задаче
    /// </summary>
    public ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();

    /// <summary>
    /// Комментарии к задаче
    /// </summary>
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
