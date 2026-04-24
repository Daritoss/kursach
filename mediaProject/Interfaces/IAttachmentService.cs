using mediaProject.Models;

namespace mediaProject.Interfaces;

/// <summary>
/// Интерфейс сервиса работы с файлами и материалами
/// </summary>
public interface IAttachmentService
{
    /// <summary>
    /// Прикрепление файла к задаче
    /// </summary>
    Task<TaskAttachment> AttachFileAsync(int taskId, string fileName, string filePath, string fileType, long fileSize, int uploadedById);

    /// <summary>
    /// Получение всех файлов задачи
    /// </summary>
    Task<IEnumerable<TaskAttachment>> GetTaskAttachmentsAsync(int taskId);

    /// <summary>
    /// Получение файла по ID
    /// </summary>
    Task<TaskAttachment?> GetAttachmentByIdAsync(int attachmentId);

    /// <summary>
    /// Удаление файла
    /// </summary>
    Task<bool> DeleteAttachmentAsync(int attachmentId, int userId);

    /// <summary>
    /// Получение истории версий файла
    /// </summary>
    Task<IEnumerable<TaskAttachment>> GetFileVersionHistoryAsync(int taskId, string fileName);

    /// <summary>
    /// Валидация типа и размера файла
    /// </summary>
    bool ValidateFile(string fileType, long fileSize);

    /// <summary>
    /// Получение разрешенных типов файлов
    /// </summary>
    IEnumerable<string> GetAllowedFileTypes();
}
