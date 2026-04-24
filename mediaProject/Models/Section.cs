namespace mediaProject.Models;

/// <summary>
/// Модель рубрики медиацентра
/// </summary>
public class Section
{
    /// <summary>
    /// Уникальный идентификатор рубрики
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название рубрики
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание рубрики
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// ID продюсера рубрики
    /// </summary>
    public int ProducerId { get; set; }

    /// <summary>
    /// Продюсер рубрики
    /// </summary>
    public User Producer { get; set; } = null!;

    /// <summary>
    /// Дата создания рубрики
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Задачи в рамках рубрики
    /// </summary>
    public ICollection<MediaTask> Tasks { get; set; } = new List<MediaTask>();
}
