namespace mediaProject.Models;

/// <summary>
/// Модель отчета
/// </summary>
public class Report
{
    /// <summary>
    /// Уникальный идентификатор отчета
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название отчета
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Дата начала периода отчета
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Дата окончания периода отчета
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// ID рубрики (если отчет по конкретной рубрике)
    /// </summary>
    public int? SectionId { get; set; }

    /// <summary>
    /// Рубрика
    /// </summary>
    public Section? Section { get; set; }

    /// <summary>
    /// Количество созданных задач
    /// </summary>
    public int TasksCreated { get; set; }

    /// <summary>
    /// Количество завершенных задач
    /// </summary>
    public int TasksCompleted { get; set; }

    /// <summary>
    /// Количество задач выполненных в срок
    /// </summary>
    public int TasksOnTime { get; set; }

    /// <summary>
    /// Количество просроченных задач
    /// </summary>
    public int TasksOverdue { get; set; }

    /// <summary>
    /// Данные в формате JSON для дополнительной аналитики
    /// </summary>
    public string JsonData { get; set; } = string.Empty;

    /// <summary>
    /// Дата создания отчета
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// ID пользователя, создавшего отчет
    /// </summary>
    public int CreatedById { get; set; }

    /// <summary>
    /// Пользователь, создавший отчет
    /// </summary>
    public User CreatedBy { get; set; } = null!;
}
