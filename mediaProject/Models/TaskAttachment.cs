namespace mediaProject.Models;

/// <summary>
/// Модель прикрепленного файла к задаче
/// </summary>
public class TaskAttachment
{
    /// <summary>
    /// Уникальный идентификатор файла
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID задачи, к которой прикреплен файл
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Задача
    /// </summary>
    public MediaTask Task { get; set; } = null!;

    /// <summary>
    /// Оригинальное имя файла
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Путь к файлу на сервере
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Тип файла (расширение)
    /// </summary>
    public string FileType { get; set; } = string.Empty;

    /// <summary>
    /// Размер файла в байтах
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// ID пользователя, загрузившего файл
    /// </summary>
    public int UploadedById { get; set; }

    /// <summary>
    /// Пользователь, загрузивший файл
    /// </summary>
    public User UploadedBy { get; set; } = null!;

    /// <summary>
    /// Дата загрузки файла
    /// </summary>
    public DateTime UploadedAt { get; set; }

    /// <summary>
    /// Версия файла (для истории изменений)
    /// </summary>
    public int Version { get; set; } = 1;
}
