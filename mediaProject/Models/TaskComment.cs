namespace mediaProject.Models;

/// <summary>
/// Модель комментария к задаче
/// </summary>
public class TaskComment
{
    /// <summary>
    /// Уникальный идентификатор комментария
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID задачи
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Задача
    /// </summary>
    public MediaTask Task { get; set; } = null!;

    /// <summary>
    /// ID автора комментария
    /// </summary>
    public int AuthorId { get; set; }

    /// <summary>
    /// Автор комментария
    /// </summary>
    public User Author { get; set; } = null!;

    /// <summary>
    /// Текст комментария
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Дата создания комментария
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Является ли комментарий запросом на доработку
    /// </summary>
    public bool IsRevisionRequest { get; set; }
}
